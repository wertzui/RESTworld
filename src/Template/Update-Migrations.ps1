<#
.SYNOPSIS
Regenerates the pre-generated "Initial" migrations of the template for SQL Server and PostgreSQL.

.DESCRIPTION
For every provider the template is instantiated into a temporary folder, "dotnet ef migrations add Initial" is run
and the result is copied back to content\MyRestWorldApp.Data\Migrations.<Provider>.
Requires the dotnet-ef tool (dotnet tool install --global dotnet-ef).

.PARAMETER NuGetSource
Optional additional NuGet source (for example a local folder with RESTworld packages which are not yet published).
#>
param(
    [string] $NuGetSource
)

$ErrorActionPreference = 'Stop'
$content = Join-Path $PSScriptRoot 'content'
$work = Join-Path ([System.IO.Path]::GetTempPath()) ("restworld-template-" + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $work | Out-Null

try {
    $templateHive = Join-Path $work 'hive'
    dotnet new install $content --debug:custom-hive $templateHive | Out-Null

    foreach ($provider in 'SqlServer', 'PostgreSql') {
        $target = Join-Path $work $provider
        dotnet new restworld -n MyRestWorldApp --database $provider --frontend false --aspire false -o $target --debug:custom-hive $templateHive
        if ($LASTEXITCODE -ne 0) { throw "dotnet new failed for $provider" }

        if ($NuGetSource) {
            @"
<configuration>
  <packageSources>
    <add key="local" value="$NuGetSource" />
  </packageSources>
</configuration>
"@ | Set-Content (Join-Path $target 'nuget.config')
        }

        Push-Location $target
        try {
            dotnet restore MyRestWorldApp.Data
            if ($LASTEXITCODE -ne 0) { throw "dotnet restore failed for $provider" }
            dotnet ef migrations add Initial --project MyRestWorldApp.Data
            if ($LASTEXITCODE -ne 0) { throw "dotnet ef failed for $provider" }
        }
        finally { Pop-Location }

        $destination = Join-Path $content "MyRestWorldApp.Data\Migrations.$provider"
        if (Test-Path $destination) { Remove-Item $destination -Recurse -Force }
        Copy-Item (Join-Path $target 'MyRestWorldApp.Data\Migrations') $destination -Recurse
        Write-Host "Updated $destination"
    }
}
finally {
    Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue
}

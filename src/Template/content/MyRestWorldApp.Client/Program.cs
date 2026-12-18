// This project hosts the Angular application. It serves the compiled Angular files as static files and provides the
// /settings endpoint from which the Angular application learns the URLs of your API(s) (see appsettings.json).

var builder = WebApplication.CreateBuilder(args);

// Calls AddRestWorld() and adds the /settings endpoint.
var rwBuilder = builder.AddRestWorldWithSpaFrontend();

var app = rwBuilder.Build();

// Calls UseRestWorld(), serves the static files and falls back to index.html for client side routes.
app.UseRestWorldWithSpaFrontend();

await app.RunAsync();

// The Angular development server forwards /settings to the ASP.NET Core host (MyRestWorldApp.Client),
// which tells the application where the API(s) live.
// The target is injected by Aspire (see MyRestWorldApp.Aspire.AppHost) as services__<resource name>__https__0.
const PROXY_CONFIG = [
    {
        context: [
            '/settings',
        ],
        target: process.env["services__RESTWORLD_RESOURCE_NAME-Client__https__0"],
        secure: process.env["NODE_ENV"] !== "development"
    }
];

console.log(`Proxy configuration:\n${JSON.stringify(PROXY_CONFIG, null, 2)}`)

module.exports = PROXY_CONFIG;

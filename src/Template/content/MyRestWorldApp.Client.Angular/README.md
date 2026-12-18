# MyRestWorldApp.Client.Angular

The Angular frontend. It uses [`@wertzui/ngx-restworld-client`](https://github.com/wertzui/RESTworld/blob/main/doc/client-development-angular.md), which renders lists and edit forms from the HAL and HAL-FORMS responses of your API, so a new endpoint only needs a menu entry (see `src/app/app.routes.ts`).

## Running

Start the Aspire AppHost (or the `MyRestWorldApp.Client` and `MyRestWorldApp` projects) and the Angular development server with `npm start`. The development server proxies `/settings` to `MyRestWorldApp.Client` (`src/proxy.conf.js`), which tells the application where your API lives. `npm start` expects the environment variable `PORT` (set by Aspire).

```powershell
npm install
npm run build
```

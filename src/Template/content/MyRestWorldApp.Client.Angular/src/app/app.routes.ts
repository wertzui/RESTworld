import { Route } from '@angular/router';
import { RESTworldSignalEditViewComponent, RESTworldSignalListViewComponent } from '@wertzui/ngx-restworld-client';
import { MenuItem } from 'primeng/api';
import { HomeComponent } from './home/home.component';

// STEP 5 of 5 when adding a new endpoint: the frontend.
//
// The two generic routes below render a list and an edit form for ANY resource of ANY API that is configured in the
// ApiUrls of MyRestWorldApp.Client/appsettings.json. The columns of the list and the fields of the form are created
// from the HAL-FORMS templates of the API, which in turn are created from your DTOs.
// So for a normal CRUD resource you only need to add an entry to AppMenu:
//
//   routerLink: ['list', '<apiName>', '<rel>']
//
//   apiName  The Name of the API in the ApiUrls (here "RESTWORLD_RESOURCE_NAME").
//   rel      The link relation of the list in the home resource of the API. It is "<Curie>:<EntityName>", where the Curie
//            is RESTworld:Curie of the API's appsettings.json (here "app"), e.g. "app:TodoItem".
//            Open the API's root URL (/) or HAL-Explorer to see all available relations.
//   queryParams  Optional OData parameters, e.g. { $orderby: 'lastChangedAt desc', $filter: 'isDone eq false' }.
//
// These components use Signal Forms (rw-signal-list / rw-signal-edit). If you prefer Reactive Forms, use
// RESTworldListViewComponent and RESTworldEditViewComponent instead and change the editLink accordingly.
//
// To customize a page, create your own component which wraps <rw-signal-list> / <rw-signal-edit>
// (or composes <rw-signal-table> / <rw-signal-form>) and add its route BEFORE the generic routes.
//
// See https://github.com/wertzui/RESTworld/blob/main/doc/client-development-angular-components.md

export const AppRoutes: Route[] = [
  {
    path: '',
    component: HomeComponent,
    pathMatch: 'full'
  },
  // Your own pages go here, before the generic routes.
  {
    path: 'list/:apiName/:rel',
    runGuardsAndResolvers: 'always', // Reloads the data when only the query parameters change.
    component: RESTworldSignalListViewComponent,
    data: { editLink: '/edit' },
  },
  {
    path: 'edit/:apiName/:rel/:uri',
    component: RESTworldSignalEditViewComponent,
  }
];

export const AppMenu: MenuItem[] = [
  {
    label: 'Todo items',
    routerLink: ['list', 'RESTWORLD_RESOURCE_NAME', 'app:TodoItem'],
    queryParams: { $orderby: 'id desc' }
  }
  // Add one entry per resource:
  // {
  //   label: 'Customers',
  //   routerLink: ['list', 'RESTWORLD_RESOURCE_NAME', 'app:Customer']
  // }
];

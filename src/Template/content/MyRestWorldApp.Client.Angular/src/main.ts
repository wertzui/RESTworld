import { provideHttpClient, withInterceptorsFromDi } from '@angular/common/http';
import { provideAnimations } from '@angular/platform-browser/animations';
import { bootstrapApplication } from '@angular/platform-browser';
import { provideRouter, withComponentInputBinding, withRouterConfig } from '@angular/router';
import { definePreset } from '@primeuix/themes';
import Aura from '@primeuix/themes/aura';
import * as base from '@primeuix/themes/aura/base';
import { ClrFormatPipe, provideRestWorld } from '@wertzui/ngx-restworld-client';
import { ConfirmationService, MessageService } from 'primeng/api';
import { providePrimeNG } from 'primeng/config';
import { AppComponent } from './app/app.component';
import { AppRoutes } from './app/app.routes';

bootstrapApplication(AppComponent, {
    providers: [
        // Loads /settings, creates one client per API and registers everything the RESTworld components need.
        provideRestWorld(),
        // To replace the generated avatars of the RESTworld components, add provideCustomAvatarGenerator(YourAvatarGenerator).
        provideHttpClient(withInterceptorsFromDi()),
        // withComponentInputBinding() is required: it binds the route parameters (apiName, rel, uri) to the component inputs.
        provideRouter(
            AppRoutes,
            withRouterConfig({ onSameUrlNavigation: 'reload' }),
            withComponentInputBinding()),
        provideAnimations(),
        providePrimeNG({
            ripple: true,
            theme: { preset: definePreset(Aura, { semantic: { primary: base.default.primitive?.blue } }) }
        }),
        // Used by the RESTworld components for toasts and confirmation dialogs.
        MessageService,
        ConfirmationService,
        ClrFormatPipe
    ]
})
.catch(err => console.error(err));

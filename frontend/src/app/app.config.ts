import { ApplicationConfig, inject, provideAppInitializer, provideBrowserGlobalErrorListeners, provideZoneChangeDetection } from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { authInterceptor } from './auth/interceptors/auth.interceptor';
import { AuthService } from './auth/services/auth.service';
import { responseInterceptor } from './auth/interceptors/response.interceptor';
import { PaginatorIntlEs } from './shared/ui/data-table/providers/paginator-intl-es';
import { MatPaginatorIntl } from '@angular/material/paginator';
export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes),
    provideHttpClient(withInterceptors([authInterceptor])),
    provideAppInitializer(() => inject(AuthService).restoreSession()),
    provideHttpClient(withInterceptors([authInterceptor, responseInterceptor])),
{ provide: MatPaginatorIntl, useClass: PaginatorIntlEs }

  ]
};

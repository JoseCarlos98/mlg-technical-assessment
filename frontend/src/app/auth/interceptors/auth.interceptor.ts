import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { tap } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { environment } from '../../../environments/environment';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  if (!request.url.startsWith(`${environment.apiUrl}/`)) return next(request);
  if (request.url === `${environment.apiUrl}/auth/login`) return next(request);

  const authService = inject(AuthService);
  const token = authService.getToken();

  if (!token) return next(request);

  const authRequest = request.clone({
    setHeaders: {
      Authorization: `Bearer ${token}`
    }
  });

  return next(authRequest).pipe(
    tap({
      error: (error: HttpErrorResponse) => {
        if (error.status === 401 && authService.getToken() === token) authService.logout();
      }
    })
  );
};
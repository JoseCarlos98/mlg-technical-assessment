import { HttpErrorResponse, HttpInterceptorFn, HttpResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse, ProblemDetails } from '../../shared/interfaces/general-interfaces';
import { NotificationService } from '../../shared/services/notification.service';

export const responseInterceptor: HttpInterceptorFn = (request, next) => {
  if (!request.url.startsWith(`${environment.apiUrl}/`)) return next(request);

  const notificationService = inject(NotificationService);

  return next(request).pipe(
    tap({
      next: event => {
        if (!(event instanceof HttpResponse) || request.method === 'GET') return;

        const response = event.body as ApiResponse<unknown> | null;

        if (response?.success && response.message) notificationService.success(response.message);
      },
      error: (error: HttpErrorResponse) => {
        if (request.url === `${environment.apiUrl}/auth/me`) return;

        const message = getErrorMessage(error);

        if (error.status === 400 || error.status === 409) notificationService.warning(message);
        else notificationService.error(message);
      }
    })
  );
};

function getErrorMessage(error: HttpErrorResponse): string {
  const problem = error.error as ProblemDetails | null;
  const validationMessage = Object.values(problem?.errors ?? {}).flat()[0];

  if (validationMessage) return validationMessage;
  if (problem?.detail) return problem.detail;
  if (problem?.title) return problem.title;

  switch (error.status) {
    case 0: return 'No fue posible conectar con el servidor.';
    case 401: return 'La sesión no es válida o ha expirado.';
    case 403: return 'No tienes permiso para realizar esta operación.';
    case 404: return 'El recurso solicitado no existe.';
    default: return 'Ocurrió un error inesperado.';
  }
}
import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';

/**
 * Logs failed requests for diagnostics and rethrows unchanged - components remain responsible
 * for turning the error into user-facing feedback via extractErrorMessages.
 */
export const errorLoggingInterceptor: HttpInterceptorFn = (req, next) =>
  next(req).pipe(
    catchError((error: unknown) => {
      if (error instanceof HttpErrorResponse) {
        console.error(`[HTTP ${error.status}] ${req.method} ${req.urlWithParams}`, error.error);
      }

      return throwError(() => error);
    }),
  );

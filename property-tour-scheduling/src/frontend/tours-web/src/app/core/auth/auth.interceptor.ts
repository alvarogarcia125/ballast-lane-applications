import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from './auth.service';

/** Adds the bearer token to our API calls and signs out when the token is rejected. */
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const token = isOwnApi(req.url) ? auth.token() : null;
  const request = token ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } }) : req;

  return next(request).pipe(
    catchError((error: unknown) => {
      if (token && error instanceof HttpErrorResponse && error.status === 401) {
        auth.logout();
      }
      return throwError(() => error);
    }),
  );
};

/** True for our APIs. An empty base URL means same-origin (production behind one host). */
export function isOwnApi(url: string): boolean {
  return [environment.toursApiUrl, environment.identityApiUrl].some((base) =>
    base ? url.startsWith(`${base}/`) : url.startsWith('/'),
  );
}

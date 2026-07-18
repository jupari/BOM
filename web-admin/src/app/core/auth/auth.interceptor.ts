import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from './auth.service';
import { catchError, throwError, switchMap } from 'rxjs';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.getAccessToken();

  if (token) {
    req = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
  }

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        const refreshToken = authService.getRefreshToken();
        if (refreshToken) {
          return authService.refreshAccessToken()!.pipe(
            switchMap(outcome => {
              if (outcome.kind !== 'success') {
                authService.logout();
                return throwError(() => error);
              }

              authService.setAuthTokens(outcome.response);

              const newReq = req.clone({
                setHeaders: {
                  Authorization: `Bearer ${outcome.response.accessToken}`
                }
              });

              return next(newReq);
            }),
            catchError(() => {
              authService.logout();
              return throwError(() => error);
            })
          );
        }
      }

      return throwError(() => error);
    })
  );
};

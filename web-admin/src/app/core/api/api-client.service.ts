import { Injectable, signal } from '@angular/core';
import { HttpClient, HttpParams, HttpResponse } from '@angular/common/http';
import { Observable, finalize } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface PaginationParams {
  pageNumber?: number;
  pageSize?: number;
}

export interface PagedResponse<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}

export interface ApiError {
  message: string;
  statusCode: number;
  timestamp: string;
}

@Injectable({
  providedIn: 'root'
})
export class ApiClientService {
  private readonly apiUrl = environment.apiUrl;
  private loadingSignal = signal(false);

  isLoading = this.loadingSignal.asReadonly();

  constructor(private http: HttpClient) {}

  get<T>(endpoint: string, params?: { [key: string]: any }) {
    this.loadingSignal.set(true);
    let httpParams = new HttpParams();

    if (params) {
      Object.keys(params).forEach(key => {
        if (params[key] !== null && params[key] !== undefined) {
          httpParams = httpParams.set(key, params[key].toString());
        }
      });
    }

    return this.http
      .get<T>(`${this.apiUrl}${endpoint}`, { params: httpParams })
      .pipe(finalize(() => this.loadingSignal.set(false)));
  }

  post<T>(endpoint: string, body: any, params?: { [key: string]: any }) {
    this.loadingSignal.set(true);
    let httpParams = new HttpParams();

    if (params) {
      Object.keys(params).forEach(key => {
        if (params[key] !== null && params[key] !== undefined) {
          httpParams = httpParams.set(key, params[key].toString());
        }
      });
    }

    return this.http
      .post<T>(`${this.apiUrl}${endpoint}`, body, { params: httpParams })
      .pipe(finalize(() => this.loadingSignal.set(false)));
  }

  put<T>(endpoint: string, body: any, params?: { [key: string]: any }) {
    this.loadingSignal.set(true);
    let httpParams = new HttpParams();

    if (params) {
      Object.keys(params).forEach(key => {
        if (params[key] !== null && params[key] !== undefined) {
          httpParams = httpParams.set(key, params[key].toString());
        }
      });
    }

    return this.http
      .put<T>(`${this.apiUrl}${endpoint}`, body, { params: httpParams })
      .pipe(finalize(() => this.loadingSignal.set(false)));
  }

  patch<T>(endpoint: string, body: any, params?: { [key: string]: any }) {
    this.loadingSignal.set(true);
    let httpParams = new HttpParams();

    if (params) {
      Object.keys(params).forEach(key => {
        if (params[key] !== null && params[key] !== undefined) {
          httpParams = httpParams.set(key, params[key].toString());
        }
      });
    }

    return this.http
      .patch<T>(`${this.apiUrl}${endpoint}`, body, { params: httpParams })
      .pipe(finalize(() => this.loadingSignal.set(false)));
  }

  /**
   * For file downloads (Excel/PDF/CSV exports). Returns the full HttpResponse so
   * callers can read Content-Disposition for the server-suggested filename — plain
   * `get<T>()` can't do this because it never requests `responseType: 'blob'`, which
   * is exactly why report/export downloads used to bypass this service entirely.
   */
  getBlob(endpoint: string, params?: { [key: string]: any }): Observable<HttpResponse<Blob>> {
    this.loadingSignal.set(true);
    let httpParams = new HttpParams();

    if (params) {
      Object.keys(params).forEach(key => {
        if (params[key] !== null && params[key] !== undefined) {
          httpParams = httpParams.set(key, params[key].toString());
        }
      });
    }

    return this.http
      .get(`${this.apiUrl}${endpoint}`, { params: httpParams, responseType: 'blob', observe: 'response' })
      .pipe(finalize(() => this.loadingSignal.set(false)));
  }

  delete<T>(endpoint: string, params?: { [key: string]: any }) {
    this.loadingSignal.set(true);
    let httpParams = new HttpParams();

    if (params) {
      Object.keys(params).forEach(key => {
        if (params[key] !== null && params[key] !== undefined) {
          httpParams = httpParams.set(key, params[key].toString());
        }
      });
    }

    return this.http
      .delete<T>(`${this.apiUrl}${endpoint}`, { params: httpParams })
      .pipe(finalize(() => this.loadingSignal.set(false)));
  }
}

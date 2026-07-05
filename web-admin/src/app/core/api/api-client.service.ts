import { Injectable, signal } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { finalize } from 'rxjs';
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

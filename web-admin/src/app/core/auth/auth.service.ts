import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { map } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  refreshToken: string;
  user: {
    id: string;
    name: string;
    email: string;
    role: 'EMPLOYEE' | 'APPROVER' | 'ADMIN';
    companyId: string;
  };
}

// Formato que retorna el backend
export interface BackendLoginResponse {
  userId: string;
  email: string;
  name: string;
  role: string;
  accessToken: string;
  refreshToken: string;
}

export interface User {
  id: string;
  name: string;
  email: string;
  role: 'EMPLOYEE' | 'APPROVER' | 'ADMIN';
  companyId: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly apiUrl = `${environment.apiUrl}/auth`;
  private readonly accessTokenKey = 'access_token';
  private readonly refreshTokenKey = 'refresh_token';
  private readonly userKey = 'user';

  private currentUserSignal = signal<User | null>(this.loadUserFromStorage());
  private accessTokenSignal = signal<string | null>(this.loadTokenFromStorage());

  currentUser = computed(() => this.currentUserSignal());
  isAuthenticated = computed(() => !!this.accessTokenSignal());
  userRole = computed(() => this.currentUserSignal()?.role);

  constructor(private http: HttpClient, private router: Router) {}

  login(request: LoginRequest) {
    return this.http.post<BackendLoginResponse>(`${this.apiUrl}/login`, request).pipe(
      map(response => this.mapBackendResponseToLoginResponse(response))
    );
  }

  private mapBackendResponseToLoginResponse(backend: BackendLoginResponse): LoginResponse {
    return {
      accessToken: backend.accessToken,
      refreshToken: backend.refreshToken,
      user: {
        id: backend.userId,
        name: backend.name,
        email: backend.email,
        role: backend.role.toUpperCase() as 'EMPLOYEE' | 'APPROVER' | 'ADMIN',
        companyId: '' // El backend no lo retorna, se establece como vacío
      }
    };
  }

  setAuthTokens(response: LoginResponse) {
    localStorage.setItem(this.accessTokenKey, response.accessToken);
    localStorage.setItem(this.refreshTokenKey, response.refreshToken);
    localStorage.setItem(this.userKey, JSON.stringify(response.user));

    this.currentUserSignal.set(response.user);
    this.accessTokenSignal.set(response.accessToken);
  }

  getAccessToken(): string | null {
    return this.accessTokenSignal();
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(this.refreshTokenKey);
  }

  logout() {
    localStorage.removeItem(this.accessTokenKey);
    localStorage.removeItem(this.refreshTokenKey);
    localStorage.removeItem(this.userKey);

    this.currentUserSignal.set(null);
    this.accessTokenSignal.set(null);

    this.router.navigate(['/auth/login']);
  }

  refreshAccessToken() {
    const refreshToken = this.getRefreshToken();
    if (!refreshToken) {
      this.logout();
      return null;
    }

    return this.http.post<BackendLoginResponse>(`${this.apiUrl}/refresh`, { refreshToken }).pipe(
      map(response => this.mapBackendResponseToLoginResponse(response))
    );
  }

  private loadTokenFromStorage(): string | null {
    return localStorage.getItem(this.accessTokenKey);
  }

  private loadUserFromStorage(): User | null {
    const userJson = localStorage.getItem(this.userKey);
    return userJson ? JSON.parse(userJson) : null;
  }

  hasRole(role: string | string[]): boolean {
    const currentRole = this.userRole();
    if (!currentRole) return false;

    const rolesArray = Array.isArray(role) ? role : [role];
    return rolesArray.includes(currentRole);
  }
}

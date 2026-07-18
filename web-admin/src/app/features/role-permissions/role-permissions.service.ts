import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

export interface RolePermissionDto {
  role: string;
  section: string;
  isEnabled: boolean;
}

export interface RolePermissionsResponse {
  permissions: RolePermissionDto[];
}

export interface UpdateRolePermissionRequest {
  role: string;
  section: string;
  isEnabled: boolean;
}

@Injectable({ providedIn: 'root' })
export class RolePermissionsService {
  private readonly url = `${environment.apiUrl}/admin/role-permissions`;

  constructor(private http: HttpClient) {}

  getAll() {
    return this.http.get<RolePermissionsResponse>(this.url);
  }

  update(req: UpdateRolePermissionRequest) {
    return this.http.patch<RolePermissionDto>(this.url, req);
  }
}

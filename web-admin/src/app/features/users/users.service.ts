import { Injectable } from '@angular/core';
import { ApiClientService, PagedResponse } from '../../core/api/api-client.service';
import { map } from 'rxjs/operators';

export type UserRole = 'Employee' | 'Approver' | 'Admin' | 'FieldAgent';

export interface User {
  id: string;
  name: string;
  email: string;
  role: UserRole;
  companyId: string;
  isActive: boolean;
  createdAt: string;
  enabledModules: string[];
}

export interface UpdateUserRoleRequest {
  role: string;
}

export interface InviteUserRequest {
  email: string;
  name: string;
  role: UserRole;
}

export const APP_MODULES = [
  { value: 'Expenses', label: 'Gastos' },
  { value: 'Visits', label: 'Visitas' },
  { value: 'Customers', label: 'Clientes' },
  { value: 'Orders', label: 'Pedidos' },
  { value: 'Portfolio', label: 'Cartera' },
  { value: 'Surveys', label: 'Encuestas' },
  { value: 'Products', label: 'Productos' }
];

@Injectable({
  providedIn: 'root'
})
export class UsersService {
  constructor(private api: ApiClientService) {}

  getUsers(pageNumber: number = 1, pageSize: number = 25) {
    return this.api.get<any>('/admin/users', {
      pageNumber,
      pageSize
    }).pipe(
      map((response: any) => {
        // Normaliza el ID: si viene como userId, cópialo a id
        const normalizeUsers = (users: any[]): User[] => {
          return users.map(user => ({
            ...user,
            id: user.id || user.userId || '00000000-0000-0000-0000-000000000000'
          })) as User[];
        };

        if (Array.isArray(response)) {
          const normalized = normalizeUsers(response);
          return {
            items: normalized.slice((pageNumber - 1) * pageSize, pageNumber * pageSize),
            totalCount: normalized.length
          } as PagedResponse<User>;
        }

        if (response?.items && Array.isArray(response.items)) {
          return {
            ...response,
            items: normalizeUsers(response.items)
          } as PagedResponse<User>;
        }

        return response as PagedResponse<User>;
      })
    );
  }

  updateUserRole(userId: string, role: string) {
    return this.api.put<User>(`/admin/users/${userId}/role`, { role });
  }

  updateUserModules(userId: string, modules: string[]) {
    return this.api.put<User>(`/admin/users/${userId}/modules`, { modules });
  }

  deactivateUser(userId: string) {
    return this.api.put<User>(`/admin/users/${userId}/deactivate`, {});
  }

  activateUser(userId: string) {
    return this.api.put<User>(`/admin/users/${userId}/activate`, {});
  }

  inviteUser(request: InviteUserRequest) {
    return this.api.post<void>('/admin/users/invite', request);
  }

  resetDevice(userId: string) {
    return this.api.post<User>(`/admin/users/${userId}/reset-device`, {});
  }

  resetPassword(userId: string) {
    return this.api.post<User>(`/admin/users/${userId}/reset-password`, {});
  }

  getFieldAgents() {
    return this.getUsers(1, 200).pipe(
      map((res: PagedResponse<User>) =>
        res.items.filter(u => u.role === 'FieldAgent' && u.isActive)
      )
    );
  }
}

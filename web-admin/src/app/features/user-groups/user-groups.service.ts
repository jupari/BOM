import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiClientService } from '../../core/api/api-client.service';

export interface UserGroupMemberDto {
  userId: string;
  userName: string;
  userEmail: string;
}

export interface UserGroupDto {
  id: string;
  companyId: string;
  name: string;
  description?: string;
  createdAt: string;
  members: UserGroupMemberDto[];
}

export interface UserGroupListResponse {
  items: UserGroupDto[];
}

export interface CreateUserGroupRequest {
  name: string;
  description?: string;
  userIds: string[];
}

export interface UpdateUserGroupRequest {
  name: string;
  description?: string;
  userIds: string[];
}

@Injectable({ providedIn: 'root' })
export class UserGroupsService {
  private api = inject(ApiClientService);

  getGroups(): Observable<UserGroupListResponse> {
    return this.api.get<UserGroupListResponse>('/usergroups');
  }

  getGroup(id: string): Observable<UserGroupDto> {
    return this.api.get<UserGroupDto>(`/usergroups/${id}`);
  }

  createGroup(request: CreateUserGroupRequest): Observable<UserGroupDto> {
    return this.api.post<UserGroupDto>('/usergroups', request);
  }

  updateGroup(id: string, request: UpdateUserGroupRequest): Observable<UserGroupDto> {
    return this.api.put<UserGroupDto>(`/usergroups/${id}`, request);
  }

  deleteGroup(id: string): Observable<void> {
    return this.api.delete<void>(`/usergroups/${id}`);
  }
}

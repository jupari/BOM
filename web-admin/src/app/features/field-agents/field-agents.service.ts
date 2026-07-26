import { Injectable } from '@angular/core';
import { ApiClientService } from '../../core/api/api-client.service';

export interface FieldAgent {
  id: string;
  name: string;
  email: string;
  phone?: string;
  zone?: string;
  isActive: boolean;
  createdAt: string;
}

export interface FieldAgentListResponse {
  items: FieldAgent[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}

export interface CreateFieldAgentRequest {
  name: string;
  email: string;
  phone?: string;
  zone?: string;
}

export interface UpdateFieldAgentRequest {
  name: string;
  phone?: string;
  zone?: string;
}

@Injectable({ providedIn: 'root' })
export class FieldAgentsService {
  constructor(private api: ApiClientService) {}

  getFieldAgents(pageNumber = 1, pageSize = 20, name?: string, email?: string, zone?: string, isActive?: boolean) {
    const params: Record<string, unknown> = { pageNumber, pageSize };
    if (name) params['name'] = name;
    if (email) params['email'] = email;
    if (zone) params['zone'] = zone;
    if (isActive !== undefined) params['isActive'] = isActive;
    return this.api.get<FieldAgentListResponse>('/admin/field-agents', params);
  }

  createFieldAgent(request: CreateFieldAgentRequest) {
    return this.api.post<FieldAgent>('/admin/field-agents', request);
  }

  updateFieldAgent(userId: string, request: UpdateFieldAgentRequest) {
    return this.api.put<FieldAgent>(`/admin/field-agents/${userId}`, request);
  }

  activate(userId: string) {
    return this.api.put<FieldAgent>(`/admin/users/${userId}/activate`, {});
  }

  deactivate(userId: string) {
    return this.api.put<FieldAgent>(`/admin/users/${userId}/deactivate`, {});
  }
}

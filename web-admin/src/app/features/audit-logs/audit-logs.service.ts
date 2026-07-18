import { Injectable } from '@angular/core';
import { ApiClientService } from '../../core/api/api-client.service';

export interface AuditLog {
  id: string;
  userId: string | null;
  userEmail: string;
  action: string;
  entityType: string | null;
  entityId: string | null;
  details: string | null;
  ipAddress: string | null;
  createdAt: string;
}

export interface AuditLogFilters {
  pageNumber?: number;
  pageSize?: number;
  action?: string;
  from?: string;
  to?: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuditLogsService {
  constructor(private api: ApiClientService) {}

  getLogs(filters: AuditLogFilters) {
    return this.api.get<AuditLog[]>('/admin/audit-logs', filters);
  }
}

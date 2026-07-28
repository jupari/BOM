import { Injectable, inject } from '@angular/core';
import { ApiClientService, PagedResponse } from '../../core/api/api-client.service';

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
  entityType?: string;
  entityId?: string;
  userEmail?: string;
  detailsSearch?: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuditLogsService {
  private api = inject(ApiClientService);

  getLogs(filters: AuditLogFilters) {
    return this.api.get<PagedResponse<AuditLog>>('/admin/audit-logs', filters);
  }

  /** Populates the Acción filter — the old dropdown was a hardcoded, security-only
   * list, so any of the new expense/report lifecycle events would show up in rows
   * but be unfilterable. */
  getDistinctActions() {
    return this.api.get<string[]>('/admin/audit-logs/actions');
  }
}

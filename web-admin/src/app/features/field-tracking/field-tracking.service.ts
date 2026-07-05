import { Injectable, inject } from '@angular/core';
import { ApiClientService } from '../../core/api/api-client.service';

export interface VisitResponse {
  id: string;
  customerId: string;
  customerName: string;
  customerLatitude?: number;
  customerLongitude?: number;
  fieldAgentId: string;
  fieldAgentName: string;
  status: 'Planned' | 'InProgress' | 'Completed' | 'Cancelled';
  notes?: string;
  visitProjectId?: string;
  visitProjectName?: string;
  assignedByUserId?: string;
  assignedByUserName?: string;
  scheduledStart?: string;
  scheduledEnd?: string;
  geofenceRadiusMeters: number;
  checkInDistanceMeters?: number;
  checkInWithinGeofence?: boolean;
  complianceStatus: 'Pending' | 'OnTime' | 'Late' | 'Missed';
  plannedAt?: string;
  checkInAt?: string;
  checkInLatitude?: number;
  checkInLongitude?: number;
  checkOutAt?: string;
  checkOutLatitude?: number;
  checkOutLongitude?: number;
  createdAt: string;
  updatedAt?: string;
}

export interface BulkVisitItem {
  customerId: string;
  fieldAgentId: string;
  notes?: string;
  scheduledStart?: string;
  scheduledEnd?: string;
}

export interface BulkCreateVisitsRequest {
  visitProjectId?: string;
  visits: BulkVisitItem[];
}

export interface BulkCreateVisitsResponse {
  createdCount: number;
  items: VisitResponse[];
}

export interface AssignVisitRequest {
  fieldAgentId?: string;
  scheduledStart?: string;
  scheduledEnd?: string;
  visitProjectId?: string;
  notes?: string;
}

export interface VisitListResponse {
  items: VisitResponse[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}

export interface AgentCompliance {
  agentId: string;
  agentName: string;
  totalVisits: number;
  onTimeCount: number;
  lateCount: number;
  missedCount: number;
}

export interface VisitComplianceSummary {
  totalVisits: number;
  onTimeCount: number;
  lateCount: number;
  missedCount: number;
  pendingCount: number;
  outOfAreaCount: number;
  completionRate: number;
  onTimeRate: number;
  byAgent: AgentCompliance[];
}

@Injectable({ providedIn: 'root' })
export class FieldTrackingService {
  private api = inject(ApiClientService);

  getVisits(params: {
    pageNumber?: number;
    pageSize?: number;
    agentId?: string;
    customerId?: string;
    status?: string;
    projectId?: string;
  } = {}) {
    return this.api.get<VisitListResponse>('/visits', {
      pageNumber: params.pageNumber ?? 1,
      pageSize: params.pageSize ?? 50,
      ...(params.agentId && { agentId: params.agentId }),
      ...(params.customerId && { customerId: params.customerId }),
      ...(params.status && { status: params.status }),
      ...(params.projectId && { projectId: params.projectId }),
    });
  }

  getLiveVisits() {
    return this.api.get<VisitResponse[]>('/visits/live');
  }

  bulkCreateVisits(request: BulkCreateVisitsRequest) {
    return this.api.post<BulkCreateVisitsResponse>('/visits/bulk', request);
  }

  assignVisit(visitId: string, request: AssignVisitRequest) {
    return this.api.put<VisitResponse>(`/visits/${visitId}/assign`, request);
  }

  cancelVisit(visitId: string) {
    return this.api.put<VisitResponse>(`/visits/${visitId}/cancel`, {});
  }

  getCompliance(params: { agentId?: string; projectId?: string; from?: string; to?: string } = {}) {
    return this.api.get<VisitComplianceSummary>('/visits/compliance', {
      ...(params.agentId && { agentId: params.agentId }),
      ...(params.projectId && { projectId: params.projectId }),
      ...(params.from && { from: params.from }),
      ...(params.to && { to: params.to }),
    });
  }
}

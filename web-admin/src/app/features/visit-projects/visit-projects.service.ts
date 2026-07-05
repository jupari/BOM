import { Injectable, inject } from '@angular/core';
import { ApiClientService } from '../../core/api/api-client.service';

export interface VisitProject {
  id: string;
  name: string;
  description?: string;
  startDate?: string;
  endDate?: string;
  status: 'Active' | 'Completed' | 'Archived';
  createdByUserId: string;
  createdByUserName: string;
  createdAt: string;
  updatedAt?: string;
}

export interface VisitProjectListResponse {
  items: VisitProject[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}

export interface AgentProgress {
  agentId: string;
  agentName: string;
  totalVisits: number;
  completedCount: number;
}

export interface VisitProjectSummary {
  projectId: string;
  projectName: string;
  totalVisits: number;
  plannedCount: number;
  inProgressCount: number;
  completedCount: number;
  cancelledCount: number;
  completionRate: number;
  byAgent: AgentProgress[];
}

export interface CreateVisitProjectRequest {
  name: string;
  description?: string;
  startDate?: string;
  endDate?: string;
}

export interface UpdateVisitProjectRequest extends CreateVisitProjectRequest {
  status: 'Active' | 'Completed' | 'Archived';
}

@Injectable({ providedIn: 'root' })
export class VisitProjectsService {
  private api = inject(ApiClientService);

  getProjects(pageNumber = 1, pageSize = 50, status?: string) {
    return this.api.get<VisitProjectListResponse>('/visitprojects', {
      pageNumber,
      pageSize,
      ...(status && { status }),
    });
  }

  getSummary(projectId: string) {
    return this.api.get<VisitProjectSummary>(`/visitprojects/${projectId}/summary`);
  }

  createProject(request: CreateVisitProjectRequest) {
    return this.api.post<VisitProject>('/visitprojects', request);
  }

  updateProject(id: string, request: UpdateVisitProjectRequest) {
    return this.api.put<VisitProject>(`/visitprojects/${id}`, request);
  }

  deleteProject(id: string) {
    return this.api.delete<void>(`/visitprojects/${id}`);
  }
}

import { Injectable } from '@angular/core';
import { ApiClientService, PagedResponse } from '../../core/api/api-client.service';
import { map } from 'rxjs/operators';

export interface ReportSummary {
  id: string;
  title: string;
  employeeName: string;
  period: string;
  status: 'DRAFT' | 'SUBMITTED' | 'APPROVED' | 'REJECTED';
  totalAmount: number;
  currency: string;
  expenseCount: number;
  submittedDate?: string;
  hasPolicyViolation?: boolean;
  policyViolationSummary?: string;
}

export interface Expense {
  id: string;
  category: string;
  amount: number;
  currency: string;
  date: string;
  description: string;
  receiptUrl?: string;
  policyViolation?: boolean;
  violationMessage?: string;
}

export interface ReportDetail {
  id: string;
  userId: string;
  title: string;
  status: 'DRAFT' | 'SUBMITTED' | 'APPROVED' | 'REJECTED';
  periodMonth: string;
  totalAmount: number;
  currency: string;
  createdAt: string;
  submittedAt?: string;
  approvedAt?: string;
  rejectionComment?: string;
  expenses: Expense[];
  employeeName: string;
  employeeEmail: string;
}

export interface ApprovalFilters {
  search?: string;
  startDate?: string;
  endDate?: string;
  sortBy?: 'date' | 'amount';
  sortOrder?: 'asc' | 'desc';
}

@Injectable({
  providedIn: 'root'
})
export class ApprovalsService {
  constructor(private api: ApiClientService) {}

  getPendingApprovals(
    pageNumber: number = 1,
    pageSize: number = 10,
    filters?: ApprovalFilters
  ) {
    const params: any = { pageNumber, pageSize };

    if (filters) {
      if (filters.search) params.search = filters.search;
      if (filters.startDate) params.startDate = filters.startDate;
      if (filters.endDate) params.endDate = filters.endDate;
      if (filters.sortBy) params.sortBy = filters.sortBy;
      if (filters.sortOrder) params.sortOrder = filters.sortOrder;
    }

    return this.api.get<any>('/approvals/pending', params).pipe(
      map((response: any) => {
        // Normaliza el ID: si viene como reportId, cópialo a id
        const normalizeReports = (reports: any[]): ReportSummary[] => {
          return reports.map(report => ({
            ...report,
            id: report.id || report.reportId || '00000000-0000-0000-0000-000000000000'
          })) as ReportSummary[];
        };

        if (Array.isArray(response)) {
          const normalized = normalizeReports(response);
          return {
            items: normalized.slice((pageNumber - 1) * pageSize, pageNumber * pageSize),
            totalCount: normalized.length
          } as PagedResponse<ReportSummary>;
        }

        if (response?.items && Array.isArray(response.items)) {
          return {
            ...response,
            items: normalizeReports(response.items)
          } as PagedResponse<ReportSummary>;
        }

        return response as PagedResponse<ReportSummary>;
      })
    );
  }

  getReportDetail(reportId: string) {
    return this.api.get<ReportDetail>(`/approvals/reports/${reportId}`);
  }

  approveReport(reportId: string) {
    return this.api.post(`/approvals/${reportId}/approve`, {});
  }

  rejectReport(reportId: string, comment: string) {
    return this.api.post(`/approvals/${reportId}/reject`, { comment });
  }

  getStats() {
    return this.api.get<{
      pendingCount: number;
      approvedThisMonth: number;
      totalThisMonth: number;
      policyAlerts: number;
    }>('/approvals/stats');
  }
}

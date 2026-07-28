import { Injectable } from '@angular/core';
import { ApiClientService, PagedResponse } from '../../core/api/api-client.service';
import { map } from 'rxjs/operators';

export interface Expense {
  id: string;
  reportId: string;
  category: string;
  amount: number;
  currency: string;
  date: string;
  description: string;
  receiptUrl?: string;
  employeeName: string;
  reportStatus: 'DRAFT' | 'SUBMITTED' | 'APPROVED' | 'REJECTED';
  policyViolation?: boolean;
  violationMessage?: string;
}

export interface ExpenseFilters {
  search?: string;
  startDate?: string;
  endDate?: string;
  categories?: string;
  statuses?: string;
  minAmount?: number;
  maxAmount?: number;
  employeeId?: string;
  policyViolationOnly?: boolean;
  sortBy?: 'date' | 'amount';
  sortOrder?: 'asc' | 'desc';
}

export interface ExpenseReport {
  id: string;
  userId: string;
  employeeName: string;
  title: string;
  status: 'Draft' | 'Submitted' | 'Approved' | 'Rejected';
  periodMonth: string;
  expenseCount: number;
  totalAmount: number;
  createdAt: string;
  submittedAt?: string;
  rejectionComment?: string;
  isActive: boolean;
  expenses: Expense[];
}

export interface Employee {
  id: string;
  name: string;
  email: string;
  role: string;
  isActive: boolean;
}

export interface CreateExpenseReportRequest {
  userId: string;
  title: string;
  periodMonth: string;
}

export interface UpdateExpenseReportRequest {
  title: string;
  periodMonth: string;
}

export interface ToggleReportStatusRequest {
  isActive: boolean;
}

export interface RejectReportRequest {
  comment: string;
}

@Injectable({
  providedIn: 'root'
})
export class ExpensesService {
  constructor(private api: ApiClientService) {}

  getExpenses(
    pageNumber: number = 1,
    pageSize: number = 10,
    filters?: ExpenseFilters
  ) {
    const params: any = { pageNumber, pageSize };

    if (filters) {
      if (filters.search) params.search = filters.search;
      if (filters.startDate) params.startDate = filters.startDate;
      if (filters.endDate) params.endDate = filters.endDate;
      if (filters.categories) params.categories = filters.categories;
      if (filters.statuses) params.statuses = filters.statuses;
      if (filters.minAmount !== undefined) params.minAmount = filters.minAmount;
      if (filters.maxAmount !== undefined) params.maxAmount = filters.maxAmount;
      if (filters.employeeId) params.employeeId = filters.employeeId;
      if (filters.policyViolationOnly) params.policyViolationOnly = filters.policyViolationOnly;
      if (filters.sortBy) params.sortBy = filters.sortBy;
      if (filters.sortOrder) params.sortOrder = filters.sortOrder;
    }

    return this.api.get<any>('/expenses', params).pipe(
      map((response: any) => {
        if (response?.items && Array.isArray(response.items)) {
          return {
            items: response.items as Expense[],
            totalCount: response.totalCount ?? response.items.length
          } as PagedResponse<Expense>;
        }
        return { items: [], totalCount: 0, pageNumber: 1, pageSize: 10, totalPages: 0 } as PagedResponse<Expense>;
      })
    );
  }

  getExpenseDetail(expenseId: string) {
    return this.api.get<Expense>(`/expenses/${expenseId}`);
  }

  updateExpense(expenseId: string, data: any) {
    return this.api.put(`/expenses/${expenseId}`, data);
  }

  deleteExpense(expenseId: string) {
    return this.api.delete(`/expenses/${expenseId}`);
  }

  /**
   * Was pointed at /expenses/export/excel, a route that never existed on the
   * backend (404) — and even if it had, ApiClientService.get() can't request a
   * blob. Now hits the real GET /expenses/export via getBlob(), reusing the same
   * filters as the table so the export always matches what's on screen.
   */
  exportExpenses(format: 'excel' | 'csv', filters?: ExpenseFilters) {
    const params: any = { format };

    if (filters) {
      if (filters.search) params.search = filters.search;
      if (filters.startDate) params.startDate = filters.startDate;
      if (filters.endDate) params.endDate = filters.endDate;
      if (filters.categories) params.categories = filters.categories;
      if (filters.statuses) params.statuses = filters.statuses;
      if (filters.minAmount !== undefined) params.minAmount = filters.minAmount;
      if (filters.maxAmount !== undefined) params.maxAmount = filters.maxAmount;
      if (filters.employeeId) params.employeeId = filters.employeeId;
      if (filters.policyViolationOnly) params.policyViolationOnly = filters.policyViolationOnly;
    }

    return this.api.getBlob('/expenses/export', params);
  }

  // Report Management Methods
  createReport(data: CreateExpenseReportRequest) {
    return this.api.post<ExpenseReport>('/expenses/reports', data).pipe(
      map((response: any) => ({
        ...response,
        id: response.id || '00000000-0000-0000-0000-000000000000'
      }))
    );
  }

  getReport(reportId: string) {
    return this.api.get<ExpenseReport>(`/expenses/reports/${reportId}`).pipe(
      map((response: any) => ({
        ...response,
        id: response.id || '00000000-0000-0000-0000-000000000000'
      }))
    );
  }

  getEmployees() {
    return this.api.get<any>('/admin/users', { pageSize: 1000 }).pipe(
      map((response: any) => (Array.isArray(response) ? response : response?.items ?? []) as Employee[])
    );
  }

  getMyReports(pageNumber: number = 1, pageSize: number = 10, userId?: string) {
    const params: any = { pageNumber, pageSize };
    if (userId) params.userId = userId;

    return this.api.get<any>('/expenses/reports', params).pipe(
      map((response: any) => {
        const normalizeReports = (reports: any[]): ExpenseReport[] => {
          return reports.map(report => ({
            ...report,
            id: report.id || report.reportId || '00000000-0000-0000-0000-000000000000',
            expenses: (report.expenses || []).map((e: any) => ({
              ...e,
              id: e.id || e.expenseId || '00000000-0000-0000-0000-000000000000'
            }))
          })) as ExpenseReport[];
        };

        if (Array.isArray(response)) {
          const normalized = normalizeReports(response);
          return {
            items: normalized,
            totalCount: normalized.length
          } as PagedResponse<ExpenseReport>;
        }

        if (response?.items && Array.isArray(response.items)) {
          return {
            ...response,
            items: normalizeReports(response.items)
          } as PagedResponse<ExpenseReport>;
        }

        return response as PagedResponse<ExpenseReport>;
      })
    );
  }

  updateReport(reportId: string, data: UpdateExpenseReportRequest) {
    return this.api.put<ExpenseReport>(`/expenses/reports/${reportId}`, data).pipe(
      map((response: any) => ({
        ...response,
        id: response.id || '00000000-0000-0000-0000-000000000000'
      }))
    );
  }

  toggleReportStatus(reportId: string, data: ToggleReportStatusRequest) {
    return this.api.patch<ExpenseReport>(`/expenses/reports/${reportId}/status`, data).pipe(
      map((response: any) => ({
        ...response,
        id: response.id || '00000000-0000-0000-0000-000000000000'
      }))
    );
  }

  adminCloseReport(reportId: string) {
    return this.api.post<ExpenseReport>(`/approvals/reports/${reportId}/close`, {}).pipe(
      map((response: any) => ({
        ...response,
        id: response.id || '00000000-0000-0000-0000-000000000000'
      }))
    );
  }

  approveReport(reportId: string) {
    return this.api.post<ExpenseReport>(`/approvals/${reportId}/approve`, {});
  }

  rejectReport(reportId: string, comment: string) {
    return this.api.post<ExpenseReport>(`/approvals/${reportId}/reject`, { comment });
  }
}

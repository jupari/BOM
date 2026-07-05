import { Injectable } from '@angular/core';
import { map } from 'rxjs';
import { ApiClientService } from '../../core/api/api-client.service';

export interface DashboardStats {
  pendingApprovals: number;
  approvedReports: number;
  rejectedReports: number;
  totalExpenses: number;
  expenseCount: number;
  averageExpense: number;
  categoryTotals: Record<string, number>;
  topCategory: string;
}

export interface CategoryStats {
  category: string;
  amount: number;
  percentage: number;
  expenseCount: number;
}

export interface MonthlyStats {
  month: string;
  approved: number;
  pending: number;
  rejected: number;
}

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
  constructor(private api: ApiClientService) {}

  getStats() {
    const now = new Date();
    return this.api.get<DashboardStats>('/admin/stats/summary', {
      year: now.getFullYear(),
      month: now.getMonth() + 1
    });
  }

  getCategoryBreakdown() {
    const now = new Date();
    return this.api.get<CategoryStats[]>('/admin/stats/categories', {
      year: now.getFullYear(),
      month: now.getMonth() + 1
    });
  }

  getMonthlyTrend() {
    return this.api.get<MonthlyStats[]>('/admin/stats/monthly-trend');
  }

  getRecentReports(limit: number = 5) {
    return this.api.get<any[]>('/approvals/pending', { pageSize: limit }).pipe(
      map((data: any) => {
        const items: any[] = Array.isArray(data) ? data : (data?.items ?? []);
        return items.map((item: any) => ({
          ...item,
          period: item.periodMonth
            ? new Date(item.periodMonth).toLocaleDateString('es-CO', { month: 'long', year: 'numeric' })
            : '-',
          currency: item.currency ?? 'COP'
        }));
      })
    );
  }
}

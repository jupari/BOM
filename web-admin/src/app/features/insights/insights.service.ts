import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiClientService } from '../../core/api/api-client.service';

export interface ExpenseAnomaly {
  expenseId: string;
  userId: string;
  userName: string;
  category: string;
  amount: number;
  categoryAverage: number;
  zScore: number;
  reason: string;
  occurredAt: string;
}

export interface PortfolioRiskItem {
  customerId: string;
  customerName: string;
  totalBalance: number;
  overdueBalance: number;
  overdueDays: number;
  riskLevel: string;
}

export interface RouteStop {
  customerId: string;
  customerName: string;
  address: string;
  latitude: number;
  longitude: number;
  priority: number;
  priorityReason: string;
  overdueBalance?: number;
}

export interface OptimizedRoute {
  agentId: string;
  agentName: string;
  date: string;
  stops: RouteStop[];
  estimatedMinutes: number;
}

@Injectable({ providedIn: 'root' })
export class InsightsService {
  private api = inject(ApiClientService);

  getExpenseAnomalies(from?: string, to?: string): Observable<ExpenseAnomaly[]> {
    const params: Record<string, any> = {};
    if (from) params['from'] = from;
    if (to) params['to'] = to;
    return this.api.get<ExpenseAnomaly[]>('/ai/expense-anomalies', params);
  }

  getPortfolioRisk(): Observable<PortfolioRiskItem[]> {
    return this.api.get<PortfolioRiskItem[]>('/ai/portfolio-risk');
  }

  getRouteSuggestion(agentId?: string, date?: string): Observable<OptimizedRoute> {
    const params: Record<string, any> = {};
    if (agentId) params['agentId'] = agentId;
    if (date) params['date'] = date;
    return this.api.get<OptimizedRoute>('/ai/route-suggestion', params);
  }
}

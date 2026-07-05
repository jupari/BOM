import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiClientService } from '../../core/api/api-client.service';

export interface InvoiceResponse {
  id: string;
  customerId: string;
  customerName: string;
  invoiceNumber: string;
  amount: number;
  balance: number;
  status: string;
  issuedAt: string;
  dueAt: string;
  notes?: string;
  createdAt: string;
}

export interface InvoiceListResponse {
  items: InvoiceResponse[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalBalance: number;
}

export interface PortfolioPaymentResponse {
  id: string;
  invoiceId: string;
  invoiceNumber: string;
  customerId: string;
  customerName: string;
  fieldAgentId: string;
  fieldAgentName: string;
  visitId?: string;
  amount: number;
  method: string;
  reference?: string;
  evidenceUrl?: string;
  notes?: string;
  paidAt: string;
}

@Injectable({ providedIn: 'root' })
export class PortfolioService {
  private api = inject(ApiClientService);

  getInvoices(params: {
    pageNumber?: number;
    pageSize?: number;
    customerId?: string;
    status?: string;
  } = {}): Observable<InvoiceListResponse> {
    return this.api.get<InvoiceListResponse>('/portfolio/invoices', params);
  }

  getPayments(params: {
    agentId?: string;
    customerId?: string;
    from?: string;
    to?: string;
  } = {}): Observable<PortfolioPaymentResponse[]> {
    return this.api.get<PortfolioPaymentResponse[]>('/portfolio/payments', params);
  }
}

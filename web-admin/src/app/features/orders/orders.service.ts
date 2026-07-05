import { Injectable, inject } from '@angular/core';
import { ApiClientService } from '../../core/api/api-client.service';

export interface OrderItemResponse {
  id: string;
  productId: string;
  productName: string;
  sku: string;
  quantity: number;
  unitPrice: number;
  subtotal: number;
}

export interface OrderResponse {
  id: string;
  customerId: string;
  customerName: string;
  fieldAgentId: string;
  fieldAgentName: string;
  visitId?: string;
  status: 'Draft' | 'Confirmed' | 'Delivered' | 'Cancelled';
  notes?: string;
  total: number;
  items: OrderItemResponse[];
  createdAt: string;
  updatedAt?: string;
}

export interface OrderListResponse {
  items: OrderResponse[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}

export interface VisitEvidenceResponse {
  id: string;
  visitId: string;
  fieldAgentId: string;
  fieldAgentName: string;
  type: string;
  fileUrl: string;
  description?: string;
  latitude?: number;
  longitude?: number;
  capturedAt: string;
}

@Injectable({ providedIn: 'root' })
export class OrdersService {
  private api = inject(ApiClientService);

  getOrders(params: {
    pageNumber?: number;
    pageSize?: number;
    customerId?: string;
    visitId?: string;
    status?: string;
    fromDate?: string;
    toDate?: string;
  } = {}) {
    return this.api.get<OrderListResponse>('/orders', {
      params: {
        pageNumber: params.pageNumber ?? 1,
        pageSize: params.pageSize ?? 50,
        ...(params.customerId && { customerId: params.customerId }),
        ...(params.visitId && { visitId: params.visitId }),
        ...(params.status && { status: params.status }),
        ...(params.fromDate && { fromDate: params.fromDate }),
        ...(params.toDate && { toDate: params.toDate }),
      }
    });
  }

  updateStatus(orderId: string, status: string) {
    return this.api.patch<OrderResponse>(`/orders/${orderId}/status`, { status });
  }

  getVisitEvidence(visitId: string) {
    return this.api.get<VisitEvidenceResponse[]>(`/visits/${visitId}/evidence`);
  }
}

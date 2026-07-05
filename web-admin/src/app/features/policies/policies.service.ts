import { Injectable } from '@angular/core';
import { ApiClientService } from '../../core/api/api-client.service';

export interface Policy {
  id: string;
  companyId: string;
  category: string;
  maxDailyAmount: number;
  maxPerExpense: number;
  requiresReceiptAbove: number;
  createdAt: string;
  updatedAt: string;
}

export interface CreatePolicyRequest {
  category: string;
  maxDailyAmount: number;
  maxPerExpense: number;
  requiresReceiptAbove: number;
}

export interface UpdatePolicyRequest {
  maxDailyAmount: number;
  maxPerExpense: number;
  requiresReceiptAbove: number;
}

@Injectable({
  providedIn: 'root'
})
export class PoliciesService {
  constructor(private api: ApiClientService) {}

  getPolicies() {
    return this.api.get<Policy[]>('/admin/policies');
  }

  createPolicy(request: CreatePolicyRequest) {
    return this.api.post<Policy>('/admin/policies', request);
  }

  updatePolicy(policyId: string, request: UpdatePolicyRequest) {
    return this.api.put<Policy>(`/admin/policies/${policyId}`, request);
  }

  deletePolicy(policyId: string) {
    return this.api.delete<void>(`/admin/policies/${policyId}`);
  }
}

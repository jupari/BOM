import { Injectable } from '@angular/core';
import { ApiClientService } from '../../core/api/api-client.service';

export interface CustomerType {
  id: string;
  companyId: string;
  name: string;
  label: string;
  isActive: boolean;
  createdAt: string;
  updatedAt: string | null;
}

export interface CreateCustomerTypeRequest {
  name: string;
  label: string;
}

export interface UpdateCustomerTypeRequest {
  label: string;
  isActive: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class CustomerTypesService {
  constructor(private api: ApiClientService) {}

  getCustomerTypes() {
    return this.api.get<CustomerType[]>('/admin/customer-types');
  }

  createCustomerType(request: CreateCustomerTypeRequest) {
    return this.api.post<CustomerType>('/admin/customer-types', request);
  }

  updateCustomerType(customerTypeId: string, request: UpdateCustomerTypeRequest) {
    return this.api.put<CustomerType>(`/admin/customer-types/${customerTypeId}`, request);
  }
}

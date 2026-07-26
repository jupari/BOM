import { Injectable } from '@angular/core';
import { ApiClientService } from '../../core/api/api-client.service';

export interface Customer {
  id: string;
  name: string;
  documentNumber?: string;
  address?: string;
  phone?: string;
  contactEmail?: string;
  latitude?: number;
  longitude?: number;
  zone?: string;
  type: string;
  companyId: string;
  assignedAgentId?: string;
  assignedAgentName?: string;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string;
}

export interface CustomerListResponse {
  items: Customer[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}

export interface CreateCustomerRequest {
  name: string;
  documentNumber?: string;
  address?: string;
  phone?: string;
  contactEmail?: string;
  latitude?: number;
  longitude?: number;
  zone?: string;
  type: string;
  assignedAgentId?: string;
}

export interface UpdateCustomerRequest extends CreateCustomerRequest {
  isActive: boolean;
}

@Injectable({ providedIn: 'root' })
export class CustomersService {
  constructor(private api: ApiClientService) {}

  getCustomers(
    pageNumber = 1, pageSize = 20, isActive?: boolean, zone?: string,
    name?: string, documentNumber?: string, phone?: string, agentName?: string, type?: string
  ) {
    const params: Record<string, unknown> = { pageNumber, pageSize };
    if (isActive !== undefined) params['isActive'] = isActive;
    if (zone)           params['zone']           = zone;
    if (name)           params['name']           = name;
    if (documentNumber) params['documentNumber'] = documentNumber;
    if (phone)          params['phone']          = phone;
    if (agentName)      params['agentName']      = agentName;
    if (type)           params['type']           = type;
    return this.api.get<CustomerListResponse>('/customers', params);
  }

  getCustomer(id: string) {
    return this.api.get<Customer>(`/customers/${id}`);
  }

  createCustomer(request: CreateCustomerRequest) {
    return this.api.post<Customer>('/customers', request);
  }

  updateCustomer(id: string, request: UpdateCustomerRequest) {
    return this.api.put<Customer>(`/customers/${id}`, request);
  }

  deleteCustomer(id: string) {
    return this.api.delete<void>(`/customers/${id}`);
  }
}

import { Injectable } from '@angular/core';
import { ApiClientService } from '../../core/api/api-client.service';

export interface Category {
  id: string;
  companyId: string;
  name: string;
  label: string;
  icon: string;
  isActive: boolean;
  createdAt: string;
  updatedAt: string | null;
}

export interface CreateCategoryRequest {
  name: string;
  label: string;
  icon: string;
}

export interface UpdateCategoryRequest {
  label: string;
  icon: string;
  isActive: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class CategoriesService {
  constructor(private api: ApiClientService) {}

  getCategories() {
    return this.api.get<Category[]>('/admin/categories');
  }

  createCategory(request: CreateCategoryRequest) {
    return this.api.post<Category>('/admin/categories', request);
  }

  updateCategory(categoryId: string, request: UpdateCategoryRequest) {
    return this.api.put<Category>(`/admin/categories/${categoryId}`, request);
  }

  deleteCategory(categoryId: string) {
    return this.api.delete<void>(`/admin/categories/${categoryId}`);
  }
}

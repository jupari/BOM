import { Injectable } from '@angular/core';
import { ApiClientService } from '../../core/api/api-client.service';

export interface ProductVariant {
  id?: string;
  sku: string;
  price: number;
  stock?: number;
  isActive?: boolean;
  attributes: Record<string, string>;
}

export interface Product {
  id: string;
  sku: string;
  name: string;
  description?: string;
  price: number;
  categoryId?: string;
  categoryName?: string;
  stock?: number;
  isActive: boolean;
  hasVariants: boolean;
  options: string[];
  variants: ProductVariant[];
  companyId: string;
  createdAt: string;
  updatedAt?: string;
}

export interface ProductListResponse {
  items: Product[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}

export interface CreateProductRequest {
  sku: string;
  name: string;
  description?: string;
  price: number;
  categoryId?: string;
  stock?: number;
  hasVariants: boolean;
  options: string[];
  variants: ProductVariant[];
}

export interface UpdateProductRequest extends CreateProductRequest {
  isActive: boolean;
}

export interface ProductCategory {
  id: string;
  name: string;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string;
}

@Injectable({ providedIn: 'root' })
export class ProductsService {
  constructor(private api: ApiClientService) {}

  getProducts(pageNumber = 1, pageSize = 20, isActive?: boolean, category?: string) {
    const params: Record<string, unknown> = { pageNumber, pageSize };
    if (isActive !== undefined) params['isActive'] = isActive;
    if (category) params['category'] = category;
    return this.api.get<ProductListResponse>('/products', params);
  }

  getProduct(id: string) {
    return this.api.get<Product>(`/products/${id}`);
  }

  createProduct(request: CreateProductRequest) {
    return this.api.post<Product>('/products', request);
  }

  updateProduct(id: string, request: UpdateProductRequest) {
    return this.api.put<Product>(`/products/${id}`, request);
  }

  deleteProduct(id: string) {
    return this.api.delete<void>(`/products/${id}`);
  }

  // Categories
  getCategories() {
    return this.api.get<{ items: ProductCategory[] }>('/product-categories');
  }

  createCategory(name: string) {
    return this.api.post<ProductCategory>('/product-categories', { name });
  }

  updateCategory(id: string, name: string, isActive: boolean) {
    return this.api.put<ProductCategory>(`/product-categories/${id}`, { name, isActive });
  }

  deleteCategory(id: string) {
    return this.api.delete<void>(`/product-categories/${id}`);
  }
}

import { Injectable, inject } from '@angular/core';
import { map } from 'rxjs/operators';
import { ApiClientService } from '../../core/api/api-client.service';

export interface CategorySummary {
  category: string;
  amount: number;
  currency: string;
  percentage: number;
  expenseCount: number;
}

export interface ReportPreview {
  month: string;
  year: number;
  employeeName?: string;
  totalAmount: number;
  currency: string;
  categories: CategorySummary[];
  expenseCount: number;
}

export interface GeneratedReport {
  id: string;
  fileName: string;
  format: 'PDF' | 'EXCEL';
  generatedAt: string;
  month: number;
  year: number;
  employeeName?: string;
}

@Injectable({
  providedIn: 'root'
})
export class ReportsService {
  private api = inject(ApiClientService);

  getReportPreview(month: number, year: number, employeeId?: string) {
    const params: any = { month, year };
    if (employeeId) params.employeeId = employeeId;

    return this.api.get<ReportPreview>('/admin/reports/preview', params);
  }

  /** Returns the full HttpResponse<Blob> — pass it to downloadBlobResponse() to save the file. */
  generateReport(month: number, year: number, format: 'PDF' | 'EXCEL', employeeId?: string) {
    const params: any = { month, year, format };
    if (employeeId) params.employeeId = employeeId;

    return this.api.getBlob('/admin/reports/generate', params);
  }

  getEmployees() {
    return this.api.get<any>('/admin/users', { pageSize: 1000 }).pipe(
      map((response: any) => (Array.isArray(response) ? response : response?.items ?? []))
    );
  }
}

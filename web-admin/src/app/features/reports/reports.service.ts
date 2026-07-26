import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { map } from 'rxjs/operators';
import { environment } from '../../../environments/environment';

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
  private readonly apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getReportPreview(
    month: number,
    year: number,
    employeeId?: string
  ) {
    let params = new HttpParams()
      .set('month', month)
      .set('year', year);

    if (employeeId) {
      params = params.set('employeeId', employeeId);
    }

    return this.http.get<ReportPreview>(
      `${this.apiUrl}/admin/reports/preview`,
      { params }
    );
  }

  generateReport(
    month: number,
    year: number,
    format: 'PDF' | 'EXCEL',
    employeeId?: string
  ) {
    let params = new HttpParams()
      .set('month', month)
      .set('year', year)
      .set('format', format);

    if (employeeId) {
      params = params.set('employeeId', employeeId);
    }

    return this.http.get(
      `${this.apiUrl}/admin/reports/generate`,
      {
        params,
        responseType: 'blob'
      }
    );
  }

  getEmployees() {
    return this.http.get<any>(`${this.apiUrl}/admin/users?pageSize=1000`).pipe(
      map((response: any) => Array.isArray(response) ? response : response?.items ?? [])
    );
  }
}

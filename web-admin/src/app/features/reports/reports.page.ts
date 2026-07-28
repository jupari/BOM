import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ReportsService, ReportPreview, GeneratedReport } from './reports.service';
import { CurrencyFormatPipe } from '../../shared/pipes/currency-format.pipe';
import { CategoryLabelPipe } from '../../shared/pipes/category-label.pipe';
import { downloadBlobResponse } from '../../shared/utils/download.util';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    CurrencyFormatPipe,
    CategoryLabelPipe
  ],
  templateUrl: './reports.page.html'
})
export class ReportsPage {
  private reportsService = inject(ReportsService);
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);

  private previewSignal = signal<ReportPreview | null>(null);
  private employeesSignal = signal<any[]>([]);
  private loadingSignal = signal(false);
  private generatingSignal = signal(false);
  private generatedReportsSignal = signal<GeneratedReport[]>([]);

  preview = this.previewSignal.asReadonly();
  employees = this.employeesSignal.asReadonly();
  loading = this.loadingSignal.asReadonly();
  generating = this.generatingSignal.asReadonly();
  generatedReports = this.generatedReportsSignal.asReadonly();

  reportForm: FormGroup;
  displayedColumns = ['generatedAt', 'month', 'employeeName', 'format', 'fileName', 'actions'];

  // Current date
  currentYear = new Date().getFullYear();
  currentMonth = new Date().getMonth() + 1;

  months = [
    { value: 1, label: 'Enero' },
    { value: 2, label: 'Febrero' },
    { value: 3, label: 'Marzo' },
    { value: 4, label: 'Abril' },
    { value: 5, label: 'Mayo' },
    { value: 6, label: 'Junio' },
    { value: 7, label: 'Julio' },
    { value: 8, label: 'Agosto' },
    { value: 9, label: 'Septiembre' },
    { value: 10, label: 'Octubre' },
    { value: 11, label: 'Noviembre' },
    { value: 12, label: 'Diciembre' }
  ];

  years = Array.from({ length: 5 }, (_, i) => this.currentYear - i);

  constructor() {
    this.reportForm = this.fb.group({
      month: [this.currentMonth, Validators.required],
      year: [this.currentYear, Validators.required],
      employeeId: [''],
      format: ['EXCEL', Validators.required]
    });

    this.loadEmployees();
    this.loadPreview();

    // effect() here used to read reportForm.get('month')?.value, but FormGroup.value
    // isn't a signal — the effect had zero reactive dependencies and only ever ran
    // once at startup, leaving the preview silently stale after any change.
    // valueChanges is the actual reactive source for a ReactiveForm.
    this.reportForm.valueChanges.subscribe(() => this.loadPreview());
  }

  loadEmployees() {
    this.reportsService.getEmployees().subscribe({
      next: (employees: any) => {
        this.employeesSignal.set(Array.isArray(employees) ? employees : employees.items || []);
      },
      error: (error) => {
        console.error('Error loading employees:', error);
      }
    });
  }

  loadPreview() {
    const month = this.reportForm.get('month')?.value;
    const year = this.reportForm.get('year')?.value;
    const employeeId = this.reportForm.get('employeeId')?.value;

    if (!month || !year) {
      this.previewSignal.set(null);
      return;
    }

    this.loadingSignal.set(true);

    this.reportsService.getReportPreview(month, year, employeeId || undefined).subscribe({
      next: (preview) => {
        this.previewSignal.set(preview);
        this.loadingSignal.set(false);
      },
      error: (error) => {
        console.error('Error loading preview:', error);
        this.snackBar.open('Error al cargar preview', 'Cerrar', { duration: 5000 });
        this.loadingSignal.set(false);
      }
    });
  }

  generateReport() {
    if (this.reportForm.invalid) {
      return;
    }

    this.generatingSignal.set(true);

    const month = this.reportForm.get('month')?.value;
    const year = this.reportForm.get('year')?.value;
    const format = this.reportForm.get('format')?.value;
    const employeeId = this.reportForm.get('employeeId')?.value;

    this.reportsService.generateReport(month, year, format, employeeId || undefined).subscribe({
      next: async (response) => {
        const monthName = this.months.find(m => m.value === month)?.label || month;
        const fallbackFileName = `reporte-${monthName}-${year}.${format === 'PDF' ? 'pdf' : 'xlsx'}`;

        try {
          await downloadBlobResponse(response, fallbackFileName);

          const report: GeneratedReport = {
            id: Date.now().toString(),
            fileName: fallbackFileName,
            format,
            generatedAt: new Date().toISOString(),
            month,
            year,
            employeeName: employeeId
              ? this.employees().find(e => e.id === employeeId)?.name
              : undefined
          };
          this.generatedReportsSignal.update(reports => [report, ...reports]);

          this.snackBar.open('Reporte generado exitosamente', 'Ok', { duration: 3000 });
        } catch (err: any) {
          this.snackBar.open(err?.message ?? 'Error al generar reporte', 'Cerrar', { duration: 5000 });
        } finally {
          this.generatingSignal.set(false);
        }
      },
      error: (error) => {
        console.error('Error generating report:', error);
        this.snackBar.open('Error al generar reporte', 'Cerrar', { duration: 5000 });
        this.generatingSignal.set(false);
      }
    });
  }

  downloadReport(report: GeneratedReport) {
    // Session-only history — there's no persisted-report endpoint to re-fetch from
    // yet (tracked separately). Re-download isn't possible; say so instead of lying.
    this.snackBar.open(
      'Este reporte ya no está disponible para volver a descargar — genera uno nuevo.',
      'Ok',
      { duration: 4000 }
    );
  }
}

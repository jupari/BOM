import { Component, signal, inject, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatDialog } from '@angular/material/dialog';
import { ExpensesService, ExpenseReport, Employee } from './expenses.service';
import { PagedResponse } from '../../core/api/api-client.service';
import { ReceiptViewerComponent } from '../../shared/components/receipt-viewer.component';
import { CategoryLabelPipe } from '../../shared/pipes/category-label.pipe';
import { CategoriesStore } from '../categories/categories.store';

@Component({
  selector: 'app-manage-reports',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, CategoryLabelPipe],
  templateUrl: './manage-reports.page.html',
  styleUrls: ['./manage-reports.page.scss']
})
export class ManageReportsPage {
  private expensesService = inject(ExpensesService);
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);
  private dialog = inject(MatDialog);
  private categoriesStore = inject(CategoriesStore);

  private reportsSignal = signal<ExpenseReport[]>([]);
  private loadingSignal = signal(false);
  private selectedReportSignal = signal<ExpenseReport | null>(null);
  private showFormSignal = signal(false);
  private editingSignal = signal(false);
  private formSubmittingSignal = signal(false);
  private pageIndexSignal = signal(0);
  private pageSizeSignal = signal(10);
  private totalSignal = signal(0);
  private employeesSignal = signal<Employee[]>([]);
  private selectedEmployeeIdSignal = signal<string>('');
  private showRejectModalSignal = signal(false);
  private rejectingReportIdSignal = signal<string | null>(null);
  private actionLoadingSignal = signal<string | null>(null);

  reports = this.reportsSignal.asReadonly();
  loading = this.loadingSignal.asReadonly();
  selectedReport = this.selectedReportSignal.asReadonly();
  showForm = this.showFormSignal.asReadonly();
  editing = this.editingSignal.asReadonly();
  formSubmitting = this.formSubmittingSignal.asReadonly();
  pageIndex = this.pageIndexSignal.asReadonly();
  pageSize = this.pageSizeSignal.asReadonly();
  total = this.totalSignal.asReadonly();
  employees = this.employeesSignal.asReadonly();
  selectedEmployeeId = this.selectedEmployeeIdSignal.asReadonly();
  showRejectModal = this.showRejectModalSignal.asReadonly();
  rejectingReportId = this.rejectingReportIdSignal.asReadonly();
  actionLoading = this.actionLoadingSignal.asReadonly();

  reportForm: FormGroup;
  rejectCommentForm: FormGroup;
  Math = Math;

  constructor() {
    this.reportForm = this.fb.group({
      userId: ['', Validators.required],
      title: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(200)]],
      periodMonth: [new Date().toISOString().split('T')[0], Validators.required]
    });

    this.rejectCommentForm = this.fb.group({
      comment: ['', [Validators.required, Validators.minLength(5)]]
    });

    this.categoriesStore.load();
    this.loadEmployees();
  }

  loadEmployees() {
    this.expensesService.getEmployees().subscribe({
      next: (employees) => {
        this.employeesSignal.set(employees);
        if (employees.length > 0) {
          this.selectedEmployeeIdSignal.set(employees[0].id);
        }
        this.loadReports();
      },
      error: (error) => {
        console.error('Error loading employees:', error);
        this.snackBar.open('Error al cargar empleados', 'Cerrar', { duration: 5000 });
      }
    });
  }

  onEmployeeFilterChange(employeeId: string) {
    this.selectedEmployeeIdSignal.set(employeeId);
    this.pageIndexSignal.set(0);
    this.loadReports();
  }

  loadReports() {
    if (!this.selectedEmployeeIdSignal()) {
      this.reportsSignal.set([]);
      this.totalSignal.set(0);
      return;
    }

    this.loadingSignal.set(true);
    const pageNum = this.pageIndexSignal() + 1;
    const pageSize = this.pageSizeSignal();

    this.expensesService.getMyReports(pageNum, pageSize, this.selectedEmployeeIdSignal()).subscribe({
      next: (response: PagedResponse<ExpenseReport>) => {
        this.reportsSignal.set(response.items);
        this.totalSignal.set(response.totalCount);
        this.loadingSignal.set(false);
      },
      error: (error) => {
        console.error('Error loading reports:', error);
        this.snackBar.open('Error al cargar reportes', 'Cerrar', { duration: 5000 });
        this.loadingSignal.set(false);
      }
    });
  }

  openCreateForm() {
    this.editingSignal.set(false);
    this.reportForm.reset({
      userId: this.selectedEmployeeIdSignal() || '',
      title: '',
      periodMonth: new Date().toISOString().split('T')[0]
    });
    this.showFormSignal.set(true);
  }

  openEditForm(report: ExpenseReport) {
    this.editingSignal.set(true);
    const periodDate = new Date(report.periodMonth).toISOString().split('T')[0];
    this.reportForm.patchValue({
      userId: report.userId,
      title: report.title,
      periodMonth: periodDate
    });
    this.reportForm.get('userId')?.disable();
    this.selectedReportSignal.set(report);
    this.showFormSignal.set(true);
  }

  closeForm() {
    this.showFormSignal.set(false);
    this.selectedReportSignal.set(null);
    this.reportForm.get('userId')?.enable();
    this.reportForm.reset();
  }

  submitForm() {
    if (this.reportForm.invalid) {
      return;
    }

    this.formSubmittingSignal.set(true);
    const formData = {
      userId: this.reportForm.get('userId')?.value,
      title: this.reportForm.get('title')?.value,
      periodMonth: new Date(this.reportForm.get('periodMonth')?.value).toISOString()
    };

    if (this.editingSignal()) {
      const reportId = this.selectedReportSignal()?.id;
      if (reportId) {
        this.expensesService.updateReport(reportId, formData).subscribe({
          next: (report) => {
            this.loadReports();
            this.closeForm();
            this.snackBar.open('Reporte actualizado exitosamente', 'Ok', { duration: 3000 });
            this.formSubmittingSignal.set(false);
          },
          error: (error) => {
            console.error('Error updating report:', error);
            this.snackBar.open('Error al actualizar reporte', 'Cerrar', { duration: 5000 });
            this.formSubmittingSignal.set(false);
          }
        });
      }
    } else {
      this.expensesService.createReport(formData).subscribe({
        next: (report) => {
          this.loadReports();
          this.closeForm();
          this.snackBar.open('Reporte creado exitosamente', 'Ok', { duration: 3000 });
          this.formSubmittingSignal.set(false);
        },
        error: (error) => {
          console.error('Error creating report:', error);
          this.snackBar.open('Error al crear reporte', 'Cerrar', { duration: 5000 });
          this.formSubmittingSignal.set(false);
        }
      });
    }
  }

  toggleReportStatus(report: ExpenseReport) {
    this.expensesService.toggleReportStatus(report.id, { isActive: !report.isActive }).subscribe({
      next: (updated) => {
        this.loadReports();
        const action = updated.isActive ? 'activado' : 'desactivado';
        this.snackBar.open(`Reporte ${action} exitosamente`, 'Ok', { duration: 3000 });
      },
      error: (error) => {
        console.error('Error toggling report status:', error);
        this.snackBar.open('Error al cambiar estado del reporte', 'Cerrar', { duration: 5000 });
      }
    });
  }

  viewReportDetails(report: ExpenseReport) {
    this.selectedReportSignal.set(report);
  }

  closeDetails() {
    this.selectedReportSignal.set(null);
  }

  getStatusColor(status: string): string {
    switch (status) {
      case 'Draft':
        return 'bg-gray-100 text-gray-800';
      case 'Submitted':
        return 'bg-blue-100 text-blue-800';
      case 'Approved':
        return 'bg-green-100 text-green-800';
      case 'Rejected':
        return 'bg-red-100 text-red-800';
      default:
        return 'bg-gray-100 text-gray-800';
    }
  }

  getStatusIcon(status: string): string {
    switch (status) {
      case 'Draft':
        return '📝';
      case 'Submitted':
        return '📤';
      case 'Approved':
        return '✅';
      case 'Rejected':
        return '❌';
      default:
        return '📄';
    }
  }

  previousPage() {
    if (this.pageIndexSignal() > 0) {
      this.pageIndexSignal.update(p => p - 1);
      this.loadReports();
    }
  }

  nextPage() {
    const maxPage = Math.ceil(this.totalSignal() / this.pageSizeSignal()) - 1;
    if (this.pageIndexSignal() < maxPage) {
      this.pageIndexSignal.update(p => p + 1);
      this.loadReports();
    }
  }

  changePageSize(size: number) {
    this.pageSizeSignal.set(size);
    this.pageIndexSignal.set(0);
    this.loadReports();
  }

  openReceiptViewer(url: string) {
    const ref = this.dialog.open(ReceiptViewerComponent, {
      width: '90vw',
      height: '90vh',
      maxWidth: '100%'
    });
    ref.componentInstance.imageUrl = url;
  }

  canEdit(report: ExpenseReport): boolean {
    return report.status === 'Draft';
  }

  closeReport(report: ExpenseReport) {
    if (report.status !== 'Draft') return;
    this.actionLoadingSignal.set(report.id);
    this.expensesService.adminCloseReport(report.id).subscribe({
      next: () => {
        this.loadReports();
        this.snackBar.open('Reporte enviado a revisión — ya aparece en la cola de Aprobaciones.', 'Ok', { duration: 4000 });
        this.actionLoadingSignal.set(null);
      },
      error: (error) => {
        console.error('Error closing report:', error);
        const msg = error?.error?.error || 'Error al cerrar el reporte';
        this.snackBar.open(msg, 'Cerrar', { duration: 5000 });
        this.actionLoadingSignal.set(null);
      }
    });
  }

  approveReport(report: ExpenseReport) {
    if (report.status !== 'Submitted') return;
    this.actionLoadingSignal.set(report.id);
    this.expensesService.approveReport(report.id).subscribe({
      next: () => {
        this.loadReports();
        this.snackBar.open('Reporte aprobado exitosamente', 'Ok', { duration: 3000 });
        this.actionLoadingSignal.set(null);
      },
      error: (error) => {
        console.error('Error approving report:', error);
        const msg = error?.error?.error || 'Error al aprobar el reporte';
        this.snackBar.open(msg, 'Cerrar', { duration: 5000 });
        this.actionLoadingSignal.set(null);
      }
    });
  }

  openRejectModal(report: ExpenseReport) {
    if (report.status !== 'Submitted') return;
    this.rejectingReportIdSignal.set(report.id);
    this.rejectCommentForm.reset();
    this.showRejectModalSignal.set(true);
  }

  closeRejectModal() {
    this.showRejectModalSignal.set(false);
    this.rejectingReportIdSignal.set(null);
    this.rejectCommentForm.reset();
  }

  confirmReject() {
    if (this.rejectCommentForm.invalid) return;
    const reportId = this.rejectingReportIdSignal();
    if (!reportId) return;

    const comment = this.rejectCommentForm.get('comment')?.value;
    this.actionLoadingSignal.set(reportId);
    this.expensesService.rejectReport(reportId, comment).subscribe({
      next: () => {
        this.loadReports();
        this.closeRejectModal();
        this.snackBar.open('Reporte rechazado', 'Ok', { duration: 3000 });
        this.actionLoadingSignal.set(null);
      },
      error: (error) => {
        console.error('Error rejecting report:', error);
        const msg = error?.error?.error || 'Error al rechazar el reporte';
        this.snackBar.open(msg, 'Cerrar', { duration: 5000 });
        this.actionLoadingSignal.set(null);
      }
    });
  }
}

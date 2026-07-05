import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatSortModule } from '@angular/material/sort';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSelectModule } from '@angular/material/select';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatDividerModule } from '@angular/material/divider';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ApprovalsService, ReportSummary, ReportDetail, ApprovalFilters } from './approvals.service';
import { SignalRService } from '../../core/signalr/signalr.service';
import { CurrencyFormatPipe } from '../../shared/pipes/currency-format.pipe';
import { ReportDetailPanelComponent } from './report-detail-panel.component';
import { ReceiptViewerComponent } from '../../shared/components/receipt-viewer.component';

@Component({
  selector: 'app-approvals',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatTableModule,
    MatPaginatorModule,
    MatSortModule,
    MatCardModule,
    MatIconModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatSelectModule,
    MatSidenavModule,
    MatDividerModule,
    MatProgressSpinnerModule,
    CurrencyFormatPipe,
    ReportDetailPanelComponent
  ],
  templateUrl: './approvals.page.html'
})
export class ApprovalsPage {
  Math = Math;

  private approvalsService = inject(ApprovalsService);
  private signalRService = inject(SignalRService);
  private fb = inject(FormBuilder);
  private dialog = inject(MatDialog);
  private snackBar = inject(MatSnackBar);

  private reportsSignal = signal<ReportSummary[]>([]);
  private loadingSignal = signal(false);
  private selectedReportSignal = signal<ReportDetail | null>(null);
  private panelOpenSignal = signal(false);

  reports = this.reportsSignal.asReadonly();
  loading = this.loadingSignal.asReadonly();
  selectedReport = this.selectedReportSignal.asReadonly();
  panelOpen = this.panelOpenSignal.asReadonly();

  displayedColumns = ['employeeName', 'period', 'expenseCount', 'totalAmount', 'submittedDate', 'hasPolicyViolation', 'actions'];

  // Pagination
  pageIndex = signal(0);
  pageSize = signal(10);
  totalElements = signal(0);

  // Filters
  filterForm: FormGroup;

  constructor() {
    this.filterForm = this.fb.group({
      search: [''],
      startDate: [''],
      endDate: [''],
      sortBy: ['date'],
      sortOrder: ['desc']
    });

    this.loadReports();
    this.setupSignalRListener();
  }

  loadReports() {
    this.loadingSignal.set(true);

    const filters: ApprovalFilters = {
      search: this.filterForm.get('search')?.value,
      startDate: this.filterForm.get('startDate')?.value,
      endDate: this.filterForm.get('endDate')?.value,
      sortBy: this.filterForm.get('sortBy')?.value,
      sortOrder: this.filterForm.get('sortOrder')?.value
    };

    this.approvalsService
      .getPendingApprovals(
        this.pageIndex() + 1,
        this.pageSize(),
        filters
      )
      .subscribe({
        next: (response) => {
          this.reportsSignal.set(response.items);
          this.totalElements.set(response.totalCount);
          this.loadingSignal.set(false);
        },
        error: (error) => {
          console.error('Error loading reports:', error);
          this.snackBar.open('Error al cargar reportes', 'Cerrar', { duration: 5000 });
          this.loadingSignal.set(false);
        }
      });
  }

  onPageChange(event: PageEvent) {
    this.pageIndex.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
    this.loadReports();
  }

  onFilterChange() {
    this.pageIndex.set(0);
    this.loadReports();
  }

  selectReport(report: ReportSummary) {
    this.loadingSignal.set(true);
    this.approvalsService.getReportDetail(report.id).subscribe({
      next: (detail) => {
        this.selectedReportSignal.set(detail);
        this.panelOpenSignal.set(true);
        this.loadingSignal.set(false);
      },
      error: (error) => {
        console.error('Error loading report detail:', error);
        this.snackBar.open('Error al cargar detalles del reporte', 'Cerrar', { duration: 5000 });
        this.loadingSignal.set(false);
      }
    });
  }

  closePanel() {
    this.panelOpenSignal.set(false);
    setTimeout(() => {
      this.selectedReportSignal.set(null);
    }, 300);
  }

  onReportAction(event: { action: string; reportId: string; comment?: string }) {
    if (event.action === 'approve') {
      this.approvalsService.approveReport(event.reportId).subscribe({
        next: () => {
          this.snackBar.open('Reporte aprobado exitosamente', 'Ok', { duration: 3000 });
          this.closePanel();
          this.loadReports();
        },
        error: (error) => {
          this.snackBar.open('Error al aprobar reporte', 'Cerrar', { duration: 5000 });
        }
      });
    } else if (event.action === 'reject') {
      this.approvalsService.rejectReport(event.reportId, event.comment || '').subscribe({
        next: () => {
          this.snackBar.open('Reporte rechazado', 'Ok', { duration: 3000 });
          this.closePanel();
          this.loadReports();
        },
        error: (error) => {
          this.snackBar.open('Error al rechazar reporte', 'Cerrar', { duration: 5000 });
        }
      });
    }
  }

  openReceiptViewer(receiptUrl: string) {
    if (receiptUrl) {
      const ref = this.dialog.open(ReceiptViewerComponent, {
        width: '90vw',
        height: '90vh',
        maxWidth: '100%'
      });
      ref.componentInstance.imageUrl = receiptUrl;
    }
  }

  private setupSignalRListener() {
    // Escuchar actualizaciones en tiempo real de SignalR
    // this.signalRService.lastReportUpdate$.subscribe((update) => {
    //   if (update) {
    //     this.loadReports();
    //   }
    // });
  }
}

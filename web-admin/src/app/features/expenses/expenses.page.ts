import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSelectModule } from '@angular/material/select';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ExpensesService, Expense, ExpenseFilters } from './expenses.service';
import { CurrencyFormatPipe } from '../../shared/pipes/currency-format.pipe';
import { CategoryLabelPipe } from '../../shared/pipes/category-label.pipe';
import { StatusBadgeComponent } from '../../shared/components/status-badge.component';
import { ReceiptViewerComponent } from '../../shared/components/receipt-viewer.component';
import { ExpenseDetailModalComponent } from './expense-detail-modal.component';

@Component({
  selector: 'app-expenses',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatTableModule,
    MatPaginatorModule,
    MatCardModule,
    MatIconModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatSelectModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    CurrencyFormatPipe,
    CategoryLabelPipe,
    StatusBadgeComponent
  ],
  templateUrl: './expenses.page.html'
})
export class ExpensesPage {
  Math = Math;

  private expensesService = inject(ExpensesService);
  private fb = inject(FormBuilder);
  private dialog = inject(MatDialog);
  private snackBar = inject(MatSnackBar);

  private expensesSignal = signal<Expense[]>([]);
  private loadingSignal = signal(false);

  expenses = this.expensesSignal.asReadonly();
  loading = this.loadingSignal.asReadonly();

  displayedColumns = ['employeeName', 'category', 'amount', 'date', 'reportStatus', 'policyViolation', 'actions'];

  // Pagination
  pageIndex = signal(0);
  pageSize = signal(10);
  totalElements = signal(0);

  // Filters
  filterForm: FormGroup;

  categories = [
    { value: 'TRANSPORTE', label: 'Transporte' },
    { value: 'ALIMENTACION', label: 'Alimentación' },
    { value: 'ALOJAMIENTO', label: 'Alojamiento' },
    { value: 'VISITA_CLIENTE', label: 'Visita Cliente' },
    { value: 'COMBUSTIBLE', label: 'Combustible' },
    { value: 'OTRO', label: 'Otro' }
  ];

  statuses = [
    { value: 'DRAFT', label: 'Borrador' },
    { value: 'SUBMITTED', label: 'Enviado' },
    { value: 'APPROVED', label: 'Aprobado' },
    { value: 'REJECTED', label: 'Rechazado' }
  ];

  constructor() {
    this.filterForm = this.fb.group({
      search: [''],
      startDate: [''],
      endDate: [''],
      categories: [''],
      statuses: [''],
      minAmount: [''],
      maxAmount: [''],
      sortBy: ['date'],
      sortOrder: ['desc']
    });

    this.loadExpenses();
  }

  loadExpenses() {
    this.loadingSignal.set(true);

    const categoriesVal = this.filterForm.get('categories')?.value;
    const statusesVal = this.filterForm.get('statuses')?.value;

    const filters: ExpenseFilters = {
      search: this.filterForm.get('search')?.value || undefined,
      startDate: this.filterForm.get('startDate')?.value || undefined,
      endDate: this.filterForm.get('endDate')?.value || undefined,
      categories: categoriesVal && categoriesVal !== '' ? String(categoriesVal) : undefined,
      statuses: statusesVal && statusesVal !== '' ? String(statusesVal) : undefined,
      minAmount: this.filterForm.get('minAmount')?.value || undefined,
      maxAmount: this.filterForm.get('maxAmount')?.value || undefined,
      sortBy: this.filterForm.get('sortBy')?.value,
      sortOrder: this.filterForm.get('sortOrder')?.value
    };

    this.expensesService
      .getExpenses(this.pageIndex() + 1, this.pageSize(), filters)
      .subscribe({
        next: (response) => {
          this.expensesSignal.set(response.items);
          this.totalElements.set(response.totalCount);
          this.loadingSignal.set(false);
        },
        error: (error) => {
          console.error('Error loading expenses:', error);
          this.snackBar.open('Error al cargar gastos', 'Cerrar', { duration: 5000 });
          this.loadingSignal.set(false);
        }
      });
  }

  onPageChange(event: PageEvent) {
    this.pageIndex.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
    this.loadExpenses();
  }

  onFilterChange() {
    this.pageIndex.set(0);
    this.loadExpenses();
  }

  selectExpense(expense: Expense) {
    this.dialog.open(ExpenseDetailModalComponent, {
      width: '600px',
      data: { expense }
    });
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

  exportToExcel() {
    this.loadingSignal.set(true);

    const exportCats = this.filterForm.get('categories')?.value;
    const exportSts = this.filterForm.get('statuses')?.value;

    const filters: ExpenseFilters = {
      search: this.filterForm.get('search')?.value || undefined,
      startDate: this.filterForm.get('startDate')?.value || undefined,
      endDate: this.filterForm.get('endDate')?.value || undefined,
      categories: exportCats && exportCats !== '' ? String(exportCats) : undefined,
      statuses: exportSts && exportSts !== '' ? String(exportSts) : undefined,
      minAmount: this.filterForm.get('minAmount')?.value || undefined,
      maxAmount: this.filterForm.get('maxAmount')?.value || undefined
    };

    this.expensesService.exportToExcel(filters).subscribe({
      next: (blob: any) => {
        const link = document.createElement('a');
        link.href = URL.createObjectURL(blob);
        link.download = `gastos-${new Date().toISOString().split('T')[0]}.xlsx`;
        link.click();
        this.snackBar.open('Archivo descargado exitosamente', 'Ok', { duration: 3000 });
        this.loadingSignal.set(false);
      },
      error: (error) => {
        console.error('Error exporting:', error);
        this.snackBar.open('Error al exportar', 'Cerrar', { duration: 5000 });
        this.loadingSignal.set(false);
      }
    });
  }

  clearFilters() {
    this.filterForm.reset({
      sortBy: 'date',
      sortOrder: 'desc'
    });
    this.pageIndex.set(0);
    this.onFilterChange();
  }
}

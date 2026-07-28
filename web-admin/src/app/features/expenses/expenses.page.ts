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
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ExpensesService, Expense, ExpenseFilters } from './expenses.service';
import { CategoriesStore } from '../categories/categories.store';
import { FieldAgentsService, FieldAgent } from '../field-agents/field-agents.service';
import { CurrencyFormatPipe } from '../../shared/pipes/currency-format.pipe';
import { CategoryLabelPipe } from '../../shared/pipes/category-label.pipe';
import { StatusBadgeComponent } from '../../shared/components/status-badge.component';
import { ReceiptViewerComponent } from '../../shared/components/receipt-viewer.component';
import { ExpenseDetailModalComponent } from './expense-detail-modal.component';
import { SearchableSelectComponent, SearchableSelectOption } from '../../shared/components/searchable-select/searchable-select.component';
import { downloadBlobResponse } from '../../shared/utils/download.util';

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
    MatCheckboxModule,
    MatProgressSpinnerModule,
    CurrencyFormatPipe,
    CategoryLabelPipe,
    StatusBadgeComponent,
    SearchableSelectComponent
  ],
  templateUrl: './expenses.page.html'
})
export class ExpensesPage {
  Math = Math;

  private expensesService = inject(ExpensesService);
  private fieldAgentsService = inject(FieldAgentsService);
  categoriesStore = inject(CategoriesStore);
  private fb = inject(FormBuilder);
  private dialog = inject(MatDialog);
  private snackBar = inject(MatSnackBar);

  private expensesSignal = signal<Expense[]>([]);
  private loadingSignal = signal(false);
  private exportingSignal = signal(false);
  private employeesSignal = signal<FieldAgent[]>([]);

  expenses = this.expensesSignal.asReadonly();
  loading = this.loadingSignal.asReadonly();
  exporting = this.exportingSignal.asReadonly();

  employeeOptions(): SearchableSelectOption[] {
    return this.employeesSignal().map(e => ({ value: e.id, label: e.name }));
  }

  displayedColumns = ['employeeName', 'category', 'amount', 'date', 'reportStatus', 'policyViolation', 'actions'];

  // Pagination
  pageIndex = signal(0);
  pageSize = signal(10);
  totalElements = signal(0);

  // Filters
  filterForm: FormGroup;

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
      employeeId: [''],
      policyViolationOnly: [false],
      sortBy: ['date'],
      sortOrder: ['desc']
    });

    this.categoriesStore.load();
    this.loadEmployees();
    this.loadExpenses();
  }

  private loadEmployees() {
    this.fieldAgentsService.getFieldAgents(1, 500, undefined, undefined, undefined, true).subscribe({
      next: (res) => this.employeesSignal.set(res.items),
      error: () => {}
    });
  }

  private buildFilters(): ExpenseFilters {
    const categoriesVal = this.filterForm.get('categories')?.value;
    const statusesVal = this.filterForm.get('statuses')?.value;

    return {
      search: this.filterForm.get('search')?.value || undefined,
      startDate: this.filterForm.get('startDate')?.value || undefined,
      endDate: this.filterForm.get('endDate')?.value || undefined,
      categories: categoriesVal && categoriesVal !== '' ? String(categoriesVal) : undefined,
      statuses: statusesVal && statusesVal !== '' ? String(statusesVal) : undefined,
      minAmount: this.filterForm.get('minAmount')?.value || undefined,
      maxAmount: this.filterForm.get('maxAmount')?.value || undefined,
      employeeId: this.filterForm.get('employeeId')?.value || undefined,
      policyViolationOnly: this.filterForm.get('policyViolationOnly')?.value || undefined,
      sortBy: this.filterForm.get('sortBy')?.value,
      sortOrder: this.filterForm.get('sortOrder')?.value
    };
  }

  loadExpenses() {
    this.loadingSignal.set(true);

    this.expensesService
      .getExpenses(this.pageIndex() + 1, this.pageSize(), this.buildFilters())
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
    this.exportingSignal.set(true);

    this.expensesService.exportExpenses('excel', this.buildFilters()).subscribe({
      next: async (response) => {
        try {
          await downloadBlobResponse(response, `gastos-${new Date().toISOString().split('T')[0]}.xlsx`);
          this.snackBar.open('Archivo descargado exitosamente', 'Ok', { duration: 3000 });
        } catch (err: any) {
          this.snackBar.open(err?.message ?? 'Error al exportar', 'Cerrar', { duration: 5000 });
        } finally {
          this.exportingSignal.set(false);
        }
      },
      error: (error) => {
        console.error('Error exporting:', error);
        this.snackBar.open('Error al exportar', 'Cerrar', { duration: 5000 });
        this.exportingSignal.set(false);
      }
    });
  }

  clearFilters() {
    this.filterForm.reset({
      policyViolationOnly: false,
      sortBy: 'date',
      sortOrder: 'desc'
    });
    this.pageIndex.set(0);
    this.onFilterChange();
  }
}

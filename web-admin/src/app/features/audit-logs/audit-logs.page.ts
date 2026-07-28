import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { AuditLogsService, AuditLog } from './audit-logs.service';

@Component({
  selector: 'app-audit-logs',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './audit-logs.page.html'
})
export class AuditLogsPage {
  private auditLogsService = inject(AuditLogsService);
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);

  private logsSignal = signal<AuditLog[]>([]);
  private loadingSignal = signal(false);
  private totalCountSignal = signal(0);
  private actionsSignal = signal<string[]>([]);

  logs = this.logsSignal.asReadonly();
  loading = this.loadingSignal.asReadonly();
  totalCount = this.totalCountSignal.asReadonly();
  actions = this.actionsSignal.asReadonly();

  pageIndex = signal(0);
  pageSize = 25;

  filterForm: FormGroup;

  constructor() {
    this.filterForm = this.fb.group({
      action: [''],
      from: [''],
      to: [''],
      entityType: [''],
      entityId: [''],
      userEmail: [''],
      detailsSearch: ['']
    });

    this.loadActions();
    this.loadLogs();
  }

  private loadActions() {
    this.auditLogsService.getDistinctActions().subscribe({
      next: (actions) => this.actionsSignal.set(actions),
      error: () => {}
    });
  }

  loadLogs() {
    this.loadingSignal.set(true);
    const f = this.filterForm.value;

    this.auditLogsService.getLogs({
      pageNumber: this.pageIndex() + 1,
      pageSize: this.pageSize,
      action: f.action || undefined,
      from: f.from || undefined,
      to: f.to || undefined,
      entityType: f.entityType || undefined,
      entityId: f.entityId || undefined,
      userEmail: f.userEmail || undefined,
      detailsSearch: f.detailsSearch || undefined
    }).subscribe({
      next: (response) => {
        this.logsSignal.set(response.items);
        this.totalCountSignal.set(response.totalCount);
        this.loadingSignal.set(false);
      },
      error: () => {
        this.snackBar.open('Error al cargar el log de auditoría', 'Cerrar', { duration: 5000 });
        this.loadingSignal.set(false);
      }
    });
  }

  /** Filters by the entity a row belongs to — used by the "Ver historial" links
   * elsewhere in the panel (e.g. a report's detail view) once wired up there. */
  filterByEntity(entityType: string, entityId: string) {
    this.filterForm.patchValue({ entityType, entityId });
    this.applyFilters();
  }

  applyFilters() {
    this.pageIndex.set(0);
    this.loadLogs();
  }

  clearFilters() {
    this.filterForm.reset({
      action: '', from: '', to: '', entityType: '', entityId: '', userEmail: '', detailsSearch: ''
    });
    this.applyFilters();
  }

  get hasActiveFilters(): boolean {
    return Object.values(this.filterForm.value).some(v => !!v);
  }

  get totalPages(): number {
    return Math.max(1, Math.ceil(this.totalCount() / this.pageSize));
  }

  goToPage(page: number) {
    const clamped = Math.max(0, Math.min(page, this.totalPages - 1));
    if (clamped === this.pageIndex()) return;
    this.pageIndex.set(clamped);
    this.loadLogs();
  }

  previousPage() {
    this.goToPage(this.pageIndex() - 1);
  }

  nextPage() {
    this.goToPage(this.pageIndex() + 1);
  }
}

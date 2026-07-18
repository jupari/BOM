import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { AuditLogsService, AuditLog } from './audit-logs.service';

const ACTIONS = [
  'Login', 'LoginFailed', 'TwoFactorChallenged', 'TwoFactorVerified', 'TwoFactorFailed',
  'PasswordChanged', 'PasswordResetByAdmin', 'RoleChanged', 'UserDeactivated', 'UserInvited',
  'DeviceBound', 'DeviceReset', 'SecurityPolicyUpdated'
];

@Component({
  selector: 'app-audit-logs',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './audit-logs.page.html'
})
export class AuditLogsPage {
  private auditLogsService = inject(AuditLogsService);
  private snackBar = inject(MatSnackBar);

  private logsSignal = signal<AuditLog[]>([]);
  private loadingSignal = signal(false);

  logs = this.logsSignal.asReadonly();
  loading = this.loadingSignal.asReadonly();

  actions = ACTIONS;
  selectedAction = '';
  fromDate = '';
  toDate = '';

  pageIndex = signal(0);
  pageSize = 25;

  constructor() {
    this.loadLogs();
  }

  loadLogs() {
    this.loadingSignal.set(true);
    this.auditLogsService.getLogs({
      pageNumber: this.pageIndex() + 1,
      pageSize: this.pageSize,
      action: this.selectedAction || undefined,
      from: this.fromDate || undefined,
      to: this.toDate || undefined
    }).subscribe({
      next: (logs) => {
        this.logsSignal.set(logs);
        this.loadingSignal.set(false);
      },
      error: () => {
        this.snackBar.open('Error al cargar el log de auditoría', 'Cerrar', { duration: 5000 });
        this.loadingSignal.set(false);
      }
    });
  }

  applyFilters() {
    this.pageIndex.set(0);
    this.loadLogs();
  }

  clearFilters() {
    this.selectedAction = '';
    this.fromDate = '';
    this.toDate = '';
    this.applyFilters();
  }

  previousPage() {
    if (this.pageIndex() > 0) {
      this.pageIndex.update(i => i - 1);
      this.loadLogs();
    }
  }

  nextPage() {
    if (this.logs().length === this.pageSize) {
      this.pageIndex.update(i => i + 1);
      this.loadLogs();
    }
  }
}

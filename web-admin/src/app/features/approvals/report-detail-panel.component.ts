import { Component, Input, Output, EventEmitter, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { ReportDetail } from './approvals.service';
import { StatusBadgeComponent } from '../../shared/components/status-badge.component';
import { CurrencyFormatPipe } from '../../shared/pipes/currency-format.pipe';
import { CategoryLabelPipe } from '../../shared/pipes/category-label.pipe';
import { normalizeReportStatus } from '../../shared/utils/status.util';

@Component({
  selector: 'app-report-detail-panel',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatIconModule,
    MatDividerModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressSpinnerModule,
    MatTooltipModule,
    StatusBadgeComponent,
    CurrencyFormatPipe,
    CategoryLabelPipe
  ],
  template: `
    <div class="detail-panel" *ngIf="report">
      <!-- Header -->
      <div class="panel-header">
        <h2>{{ report.title }}</h2>
        <p class="employee-info">{{ report.employeeName }} • {{ report.employeeEmail }}</p>
      </div>

      <mat-divider></mat-divider>

      <!-- Summary -->
      <div class="summary-section">
        <div class="summary-row">
          <span class="label">Estado:</span>
          <app-status-badge [status]="report.status"></app-status-badge>
        </div>
        <div class="summary-row">
          <span class="label">Período:</span>
          <span>{{ report.periodMonth }}</span>
        </div>
        <div class="summary-row">
          <span class="label">Total:</span>
          <span class="amount">{{ report.totalAmount | currencyFormat: report.currency }}</span>
        </div>
        <div class="summary-row">
          <span class="label">Gastos:</span>
          <span>{{ report.expenses.length }} registrados</span>
        </div>
        <div class="summary-row" *ngIf="report.submittedAt">
          <span class="label">Enviado:</span>
          <span>{{ report.submittedAt | date: 'short' }}</span>
        </div>
      </div>

      <mat-divider></mat-divider>

      <!-- Expenses List -->
      <div class="expenses-section">
        <h3>Gastos Registrados</h3>
        <div class="expenses-list">
          <div *ngFor="let expense of report.expenses" class="expense-item" [class.violation]="expense.policyViolation">
            <div class="expense-header">
              <div class="expense-info">
                <mat-icon class="category-icon">{{ (expense.category | categoryLabel).icon }}</mat-icon>
                <div class="expense-details">
                  <p class="category">{{ (expense.category | categoryLabel).label }}</p>
                  <p class="description">{{ expense.description }}</p>
                </div>
              </div>
              <span class="amount">{{ expense.amount | currencyFormat: expense.currency }}</span>
            </div>
            <div class="expense-meta">
              <span class="date">{{ expense.date | date: 'short' }}</span>
              <button
                *ngIf="expense.receiptUrl"
                mat-icon-button
                matTooltip="Ver recibo"
                (click)="onViewReceipt(expense.receiptUrl)"
                class="receipt-button"
              >
                <mat-icon>image</mat-icon>
              </button>
              <span *ngIf="expense.policyViolation" class="violation-badge">
                <mat-icon>warning</mat-icon>
                {{ expense.violationMessage }}
              </span>
            </div>
          </div>
        </div>
      </div>

      <mat-divider></mat-divider>

      <!-- Actions -->
      <div class="actions-section" *ngIf="isSubmitted">
        <button mat-raised-button color="primary" (click)="onApprove()" [disabled]="processing()">
          <mat-spinner diameter="20" *ngIf="processing()"></mat-spinner>
          <span *ngIf="!processing()"><mat-icon>check</mat-icon>Aprobar</span>
        </button>

        <button mat-stroked-button color="warn" (click)="toggleRejectForm()" [disabled]="processing()">
          <mat-icon>close</mat-icon>
          Rechazar
        </button>
      </div>

      <!-- Reject Form -->
      <div class="reject-section" *ngIf="showRejectForm() && isSubmitted">
        <form [formGroup]="rejectForm" (ngSubmit)="onReject()">
          <mat-form-field appearance="fill" class="full-width">
            <mat-label>Comentario de rechazo</mat-label>
            <textarea matInput formControlName="comment" rows="4" placeholder="Explique por qué rechaza este reporte..."></textarea>
            <mat-error *ngIf="rejectForm.get('comment')?.hasError('required')">
              El comentario es obligatorio
            </mat-error>
            <mat-error *ngIf="rejectForm.get('comment')?.hasError('minlength')">
              Mínimo 10 caracteres
            </mat-error>
          </mat-form-field>

          <div class="reject-actions">
            <button type="button" mat-stroked-button (click)="toggleRejectForm()">
              Cancelar
            </button>
            <button type="submit" mat-raised-button color="warn" [disabled]="rejectForm.invalid || processing()">
              <mat-spinner diameter="20" *ngIf="processing()"></mat-spinner>
              <span *ngIf="!processing()">Confirmar Rechazo</span>
            </button>
          </div>
        </form>
      </div>

      <!-- Rejection Info -->
      <div class="rejection-info" *ngIf="isRejected && report.rejectionComment">
        <mat-icon>info</mat-icon>
        <div>
          <p class="label">Motivo del rechazo:</p>
          <p class="comment">{{ report.rejectionComment }}</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .detail-panel {
      display: flex;
      flex-direction: column;
      height: 100%;
      overflow-y: auto;

      .panel-header {
        padding: 24px;
        background-color: #f9fafb;

        h2 {
          margin: 0 0 8px 0;
          font-size: 20px;
          color: #1f2937;
        }

        .employee-info {
          margin: 0;
          color: #6b7280;
          font-size: 14px;
        }
      }

      .summary-section,
      .expenses-section,
      .actions-section,
      .reject-section,
      .rejection-info {
        padding: 16px 24px;
      }

      .summary-section {
        display: flex;
        flex-direction: column;
        gap: 12px;

        .summary-row {
          display: flex;
          justify-content: space-between;
          align-items: center;
          font-size: 14px;

          .label {
            font-weight: 600;
            color: #6b7280;
          }

          .amount {
            font-weight: 600;
            color: #1f2937;
            font-size: 16px;
          }
        }
      }

      .expenses-section {
        flex: 1;

        h3 {
          margin: 0 0 12px 0;
          font-size: 16px;
          color: #1f2937;
        }

        .expenses-list {
          display: flex;
          flex-direction: column;
          gap: 12px;

          .expense-item {
            padding: 12px;
            border: 1px solid #e5e7eb;
            border-radius: 8px;
            background-color: #fafbfc;

            &.violation {
              background-color: #fef2f2;
              border-color: #fca5a5;
            }

            .expense-header {
              display: flex;
              justify-content: space-between;
              align-items: center;
              margin-bottom: 8px;

              .expense-info {
                display: flex;
                gap: 12px;
                flex: 1;

                .category-icon {
                  color: #1e40af;
                }

                .expense-details {
                  .category {
                    margin: 0;
                    font-weight: 600;
                    color: #1f2937;
                    font-size: 14px;
                  }

                  .description {
                    margin: 2px 0 0 0;
                    color: #6b7280;
                    font-size: 12px;
                  }
                }
              }

              .amount {
                font-weight: 600;
                color: #1f2937;
              }
            }

            .expense-meta {
              display: flex;
              justify-content: space-between;
              align-items: center;
              font-size: 12px;
              color: #9ca3af;

              .receipt-button {
                color: #0284c7;
              }

              .violation-badge {
                display: flex;
                align-items: center;
                gap: 4px;
                background-color: #fee2e2;
                color: #991b1b;
                padding: 2px 8px;
                border-radius: 4px;
                font-size: 11px;
                font-weight: 500;

                mat-icon {
                  font-size: 12px;
                  width: 12px;
                  height: 12px;
                }
              }
            }
          }
        }
      }

      .actions-section {
        display: flex;
        gap: 12px;

        button {
          flex: 1;
          text-transform: none;
          font-weight: 500;

          mat-icon {
            margin-right: 4px;
          }
        }
      }

      .reject-section {
        background-color: #fef2f2;
        border-top: 1px solid #fca5a5;

        form {
          display: flex;
          flex-direction: column;
          gap: 12px;

          .full-width {
            width: 100%;
          }

          .reject-actions {
            display: flex;
            gap: 12px;

            button {
              flex: 1;
              text-transform: none;
            }
          }
        }
      }

      .rejection-info {
        background-color: #eff6ff;
        border: 1px solid #bfdbfe;
        border-radius: 8px;
        display: flex;
        gap: 12px;
        color: #1e40af;

        mat-icon {
          flex-shrink: 0;
        }

        .label {
          font-weight: 600;
          margin: 0 0 4px 0;
        }

        .comment {
          margin: 0;
          font-size: 14px;
          color: #1e3a8a;
        }
      }
    }
  `]
})
export class ReportDetailPanelComponent {
  @Input() report: ReportDetail | null = null;
  @Output() approve = new EventEmitter<void>();
  @Output() reject = new EventEmitter<string>();
  @Output() viewReceipt = new EventEmitter<string>();

  private fb = new FormBuilder();
  rejectForm: FormGroup;
  showRejectForm = signal(false);
  processing = signal(false);

  constructor() {
    this.rejectForm = this.fb.group({
      comment: ['', [Validators.required, Validators.minLength(10)]]
    });
  }

  // The backend serializes report status in PascalCase ("Submitted"), not the
  // "SUBMITTED" this panel used to compare against directly — that mismatch meant
  // Aprobar/Rechazar never rendered for a pending report.
  get isSubmitted(): boolean {
    return normalizeReportStatus(this.report?.status) === 'SUBMITTED';
  }

  get isRejected(): boolean {
    return normalizeReportStatus(this.report?.status) === 'REJECTED';
  }

  toggleRejectForm() {
    this.showRejectForm.update(v => !v);
    if (!this.showRejectForm()) {
      this.rejectForm.reset();
    }
  }

  onApprove() {
    this.processing.set(true);
    this.approve.emit();
  }

  onReject() {
    if (this.rejectForm.valid) {
      this.processing.set(true);
      this.reject.emit(this.rejectForm.get('comment')?.value);
    }
  }

  onViewReceipt(url: string) {
    this.viewReceipt.emit(url);
  }
}

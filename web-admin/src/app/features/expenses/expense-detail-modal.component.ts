import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatDividerModule } from '@angular/material/divider';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Expense } from './expenses.service';
import { CurrencyFormatPipe } from '../../shared/pipes/currency-format.pipe';
import { CategoryLabelPipe } from '../../shared/pipes/category-label.pipe';
import { StatusBadgeComponent } from '../../shared/components/status-badge.component';

@Component({
  selector: 'app-expense-detail-modal',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule,
    MatCardModule,
    MatIconModule,
    MatButtonModule,
    MatDividerModule,
    MatTooltipModule,
    CurrencyFormatPipe,
    CategoryLabelPipe,
    StatusBadgeComponent
  ],
  template: `
    <div class="modal-container">
      <!-- Header -->
      <div class="modal-header">
        <h2>Detalle del Gasto</h2>
        <button mat-icon-button (click)="closeDialog()">
          <mat-icon>close</mat-icon>
        </button>
      </div>

      <mat-divider></mat-divider>

      <!-- Content -->
      <div class="modal-content" *ngIf="expense">
        <!-- Basic Info -->
        <mat-card class="info-card">
          <mat-card-header>
            <mat-card-title>Información General</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="info-grid">
              <div class="info-row">
                <span class="label">Empleado:</span>
                <span class="value">{{ expense.employeeName }}</span>
              </div>
              <div class="info-row">
                <span class="label">Categoría:</span>
                <span class="value">{{ (expense.category | categoryLabel).label }}</span>
              </div>
              <div class="info-row">
                <span class="label">Monto:</span>
                <span class="value amount">{{ expense.amount | currencyFormat: expense.currency }}</span>
              </div>
              <div class="info-row">
                <span class="label">Fecha:</span>
                <span class="value">{{ expense.date | date: 'long' }}</span>
              </div>
              <div class="info-row">
                <span class="label">Estado del Reporte:</span>
                <span class="value">
                  <app-status-badge [status]="expense.reportStatus"></app-status-badge>
                </span>
              </div>
            </div>
          </mat-card-content>
        </mat-card>

        <!-- Description -->
        <mat-card class="description-card">
          <mat-card-header>
            <mat-card-title>Descripción</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <p>{{ expense.description || 'Sin descripción' }}</p>
          </mat-card-content>
        </mat-card>

        <!-- Receipt -->
        <mat-card class="receipt-card" *ngIf="expense.receiptUrl">
          <mat-card-header>
            <mat-card-title>Recibo</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <img [src]="expense.receiptUrl" alt="Receipt" class="receipt-image" />
            <button
              mat-raised-button
              color="primary"
              (click)="viewFullSize()"
              class="view-button"
            >
              <mat-icon>fullscreen</mat-icon>
              Ver a Tamaño Completo
            </button>
          </mat-card-content>
        </mat-card>

        <!-- Policy Violation -->
        <mat-card class="violation-card" *ngIf="expense.policyViolation">
          <mat-card-header>
            <mat-card-title>
              <mat-icon class="violation-icon">warning</mat-icon>
              Alerta de Política
            </mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <p>{{ expense.violationMessage }}</p>
          </mat-card-content>
        </mat-card>
      </div>

      <mat-divider></mat-divider>

      <!-- Footer -->
      <div class="modal-footer">
        <button mat-raised-button (click)="closeDialog()">
          Cerrar
        </button>
      </div>
    </div>
  `,
  styles: [`
    .modal-container {
      display: flex;
      flex-direction: column;
      max-height: 90vh;
      min-width: 500px;

      .modal-header {
        display: flex;
        align-items: center;
        justify-content: space-between;
        padding: 16px 24px;

        h2 {
          margin: 0;
          font-size: 20px;
          color: #1f2937;
        }
      }

      .modal-content {
        flex: 1;
        overflow-y: auto;
        padding: 24px;
        display: flex;
        flex-direction: column;
        gap: 16px;

        mat-card {
          border-radius: 8px;

          mat-card-header {
            margin-bottom: 12px;

            mat-card-title {
              margin: 0;
              font-size: 16px;
              display: flex;
              align-items: center;
              gap: 8px;

              .violation-icon {
                color: #d97706;
              }
            }
          }

          mat-card-content {
            padding: 0;

            .info-grid {
              display: flex;
              flex-direction: column;
              gap: 12px;

              .info-row {
                display: flex;
                justify-content: space-between;
                align-items: center;

                .label {
                  font-weight: 600;
                  color: #6b7280;
                  font-size: 14px;
                }

                .value {
                  color: #1f2937;

                  &.amount {
                    font-weight: 600;
                    font-size: 16px;
                  }
                }
              }
            }

            p {
              margin: 0;
              color: #4b5563;
              line-height: 1.6;
            }

            .receipt-image {
              max-width: 100%;
              max-height: 300px;
              border-radius: 8px;
              margin-bottom: 12px;
              object-fit: contain;
            }

            .view-button {
              width: 100%;
              text-transform: none;
              font-weight: 500;
            }
          }
        }

        .violation-card {
          background-color: #fef2f2;
          border: 1px solid #fca5a5;

          mat-card-content {
            color: #991b1b;
          }
        }
      }

      .modal-footer {
        padding: 16px 24px;
        display: flex;
        justify-content: flex-end;
        gap: 12px;

        button {
          text-transform: none;
          font-weight: 500;
        }
      }
    }
  `]
})
export class ExpenseDetailModalComponent {
  expense: Expense | null = null;

  constructor(
    @Inject(MAT_DIALOG_DATA) public data: { expense: Expense },
    private dialogRef: MatDialogRef<ExpenseDetailModalComponent>
  ) {
    this.expense = data.expense;
  }

  closeDialog() {
    this.dialogRef.close();
  }

  viewFullSize() {
    if (this.expense?.receiptUrl) {
      window.open(this.expense.receiptUrl, '_blank');
    }
  }
}

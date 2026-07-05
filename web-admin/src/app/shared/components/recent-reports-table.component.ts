import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatTooltipModule } from '@angular/material/tooltip';
import { StatusBadgeComponent } from './status-badge.component';
import { CurrencyFormatPipe } from '../pipes/currency-format.pipe';

@Component({
  selector: 'app-recent-reports-table',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatTableModule,
    MatIconModule,
    MatButtonModule,
    MatTooltipModule,
    StatusBadgeComponent,
    CurrencyFormatPipe
  ],
  template: `
    <mat-card class="table-card">
      <mat-card-header>
        <mat-card-title>Reportes Recientes</mat-card-title>
        <p class="subtitle">Últimas acciones de aprobación</p>
      </mat-card-header>

      <mat-card-content>
        <div class="table-container" *ngIf="reports && reports.length > 0">
          <table mat-table [dataSource]="reports" class="reports-table">
            <!-- Employee Column -->
            <ng-container matColumnDef="employee">
              <th mat-header-cell *matHeaderCellDef>Empleado</th>
              <td mat-cell *matCellDef="let element">{{ element.employeeName }}</td>
            </ng-container>

            <!-- Period Column -->
            <ng-container matColumnDef="period">
              <th mat-header-cell *matHeaderCellDef>Período</th>
              <td mat-cell *matCellDef="let element">{{ element.period }}</td>
            </ng-container>

            <!-- Amount Column -->
            <ng-container matColumnDef="amount">
              <th mat-header-cell *matHeaderCellDef align="right">Monto</th>
              <td mat-cell *matCellDef="let element" align="right">{{ element.totalAmount | currencyFormat: element.currency }}</td>
            </ng-container>

            <!-- Status Column -->
            <ng-container matColumnDef="status">
              <th mat-header-cell *matHeaderCellDef>Estado</th>
              <td mat-cell *matCellDef="let element">
                <app-status-badge [status]="element.status"></app-status-badge>
              </td>
            </ng-container>

            <!-- Actions Column -->
            <ng-container matColumnDef="actions">
              <th mat-header-cell *matHeaderCellDef align="center">Acción</th>
              <td mat-cell *matCellDef="let element" align="center">
                <button mat-icon-button matTooltip="Ver detalles">
                  <mat-icon>arrow_forward</mat-icon>
                </button>
              </td>
            </ng-container>

            <tr mat-header-row *matHeaderRowDef="displayedColumns; sticky: true"></tr>
            <tr mat-row *matRowDef="let row; columns: displayedColumns;" class="data-row"></tr>
          </table>
        </div>

        <div class="empty-state" *ngIf="!reports || reports.length === 0">
          <mat-icon>inbox</mat-icon>
          <p>No hay reportes recientes</p>
        </div>
      </mat-card-content>
    </mat-card>
  `,
  styles: [`
    .table-card {
      border-radius: 12px;

      mat-card-header {
        display: flex;
        flex-direction: column;
        margin-bottom: 0;
        padding-bottom: 16px;
        border-bottom: 1px solid #e5e7eb;

        mat-card-title {
          margin: 0 0 4px 0;
          font-size: 18px;
        }

        .subtitle {
          margin: 0;
          font-size: 13px;
          color: #9ca3af;
        }
      }

      mat-card-content {
        padding: 24px;

        .table-container {
          overflow-x: auto;

          table.reports-table {
            width: 100%;
            border-collapse: collapse;

            th {
              background-color: #f9fafb;
              padding: 12px 16px;
              font-weight: 600;
              font-size: 12px;
              text-transform: uppercase;
              letter-spacing: 0.5px;
              color: #6b7280;
              text-align: left;
              border-bottom: 1px solid #e5e7eb;
              position: sticky;
              top: 0;
              z-index: 10;

              &[align="right"] {
                text-align: right;
              }

              &[align="center"] {
                text-align: center;
              }
            }

            td {
              padding: 12px 16px;
              border-bottom: 1px solid #f3f4f6;
              color: #1f2937;
              font-size: 14px;

              &[align="right"] {
                text-align: right;
              }

              &[align="center"] {
                text-align: center;
              }
            }

            tbody tr.data-row {
              transition: background-color 0.2s;

              &:hover {
                background-color: #f9fafb;
              }
            }
          }
        }

        .empty-state {
          display: flex;
          flex-direction: column;
          align-items: center;
          justify-content: center;
          padding: 48px 24px;
          color: #9ca3af;

          mat-icon {
            font-size: 48px;
            width: 48px;
            height: 48px;
            margin-bottom: 16px;
            opacity: 0.5;
          }

          p {
            margin: 0;
            font-size: 14px;
          }
        }
      }
    }
  `]
})
export class RecentReportsTableComponent {
  @Input() reports: any[] = [];
  displayedColumns = ['employee', 'period', 'amount', 'status', 'actions'];
}

import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-kpi-card',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatIconModule],
  template: `
    <mat-card class="kpi-card">
      <mat-card-content>
        <div class="kpi-icon" [style.color]="color">
          <mat-icon>{{ icon }}</mat-icon>
        </div>

        <div class="kpi-content">
          <p class="kpi-title">{{ title }}</p>

          <div class="kpi-value-section">
            <p class="kpi-value">{{ value | number }}</p>
            <span class="kpi-unit" *ngIf="unit">{{ unit }}</span>
          </div>

          <div class="kpi-delta" *ngIf="delta !== undefined" [class.positive]="delta > 0" [class.negative]="delta < 0" [class.neutral]="delta === 0">
            <mat-icon class="delta-icon">{{ delta > 0 ? 'trending_up' : delta < 0 ? 'trending_down' : 'trending_flat' }}</mat-icon>
            <span class="delta-value">{{ delta > 0 ? '+' : '' }}{{ delta }}% vs mes anterior</span>
          </div>
        </div>
      </mat-card-content>
    </mat-card>
  `,
  styles: [`
    .kpi-card {
      border-radius: 12px;
      overflow: hidden;
      transition: all 0.3s ease;
      cursor: pointer;

      &:hover {
        transform: translateY(-4px);
        box-shadow: 0 12px 24px rgba(0, 0, 0, 0.15);
      }

      mat-card-content {
        display: flex;
        align-items: flex-start;
        gap: 16px;
        padding: 20px;

        .kpi-icon {
          display: flex;
          align-items: center;
          justify-content: center;
          width: 56px;
          height: 56px;
          border-radius: 12px;
          background-color: rgba(0, 0, 0, 0.05);
          flex-shrink: 0;

          mat-icon {
            font-size: 28px;
            width: 28px;
            height: 28px;
          }
        }

        .kpi-content {
          flex: 1;

          .kpi-title {
            margin: 0;
            font-size: 12px;
            color: #9ca3af;
            font-weight: 600;
            text-transform: uppercase;
            letter-spacing: 0.5px;
          }

          .kpi-value-section {
            display: flex;
            align-items: baseline;
            gap: 8px;
            margin: 8px 0;

            .kpi-value {
              margin: 0;
              font-size: 28px;
              font-weight: 700;
              color: #1f2937;
            }

            .kpi-unit {
              font-size: 12px;
              color: #9ca3af;
            }
          }

          .kpi-delta {
            display: flex;
            align-items: center;
            gap: 6px;
            font-size: 12px;
            padding: 4px 8px;
            border-radius: 6px;
            width: fit-content;

            .delta-icon {
              font-size: 16px;
              width: 16px;
              height: 16px;
            }

            .delta-value {
              font-weight: 500;
            }

            &.positive {
              background-color: #dcfce7;
              color: #166534;
            }

            &.negative {
              background-color: #fee2e2;
              color: #991b1b;
            }

            &.neutral {
              background-color: #f3f4f6;
              color: #6b7280;
            }
          }
        }
      }
    }
  `]
})
export class KpiCardComponent {
  @Input() title: string = '';
  @Input() value: number = 0;
  @Input() unit: string | null = null;
  @Input() delta: number | undefined = undefined;
  @Input() icon: string = 'dashboard';
  @Input() color: string = '#1e40af';
}

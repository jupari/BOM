import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-kpi-card',
  standalone: true,
  imports: [CommonModule, MatIconModule],
  template: `
    <div class="kpi-card">
      <div class="kpi-icon" [ngClass]="'icon-wrap-' + (colorClass || 'blue')">
        <mat-icon>{{ icon }}</mat-icon>
      </div>

      <div class="kpi-content">
        <p class="kpi-title">{{ title }}</p>

        <div class="kpi-value-section">
          <p class="kpi-value">{{ value | number }}</p>
          <span class="kpi-unit" *ngIf="unit">{{ unit }}</span>
        </div>

        @if (delta !== undefined) {
          <div class="kpi-delta" [ngClass]="'delta-' + (delta > 0 ? 'positive' : delta < 0 ? 'negative' : 'neutral')">
            <mat-icon class="delta-icon">{{ delta > 0 ? 'trending_up' : delta < 0 ? 'trending_down' : 'trending_flat' }}</mat-icon>
            <span class="delta-value">{{ delta > 0 ? '+' : '' }}{{ delta }}% vs mes anterior</span>
          </div>
        }
      </div>
    </div>
  `,
  styles: [`
    .kpi-card {
      display: flex;
      align-items: flex-start;
      gap: 16px;
      padding: 20px;
      background-color: var(--card-bg);
      border: 1px solid var(--card-border);
      border-radius: 14px;
      transition: all 0.15s ease;
      cursor: pointer;

      &:hover {
        transform: translateY(-2px);
        border-color: var(--accent-primary);
      }

      .kpi-icon {
        display: flex;
        align-items: center;
        justify-content: center;
        width: 46px;
        height: 46px;
        border-radius: 11px;
        flex-shrink: 0;

        mat-icon {
          font-size: 22px;
          width: 22px;
          height: 22px;
        }
      }

      .kpi-content {
        flex: 1;

        .kpi-title {
          margin: 0;
          font-size: 12px;
          color: var(--text-secondary);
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
            font-size: 26px;
            font-weight: 800;
            color: var(--text-primary);
            line-height: 1;
          }

          .kpi-unit {
            font-size: 12px;
            color: var(--text-secondary);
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
          margin-top: 8px;
          font-weight: 500;

          .delta-icon {
            font-size: 14px;
            width: 14px;
            height: 14px;
          }

          &.delta-positive {
            background-color: var(--badge-approved-bg);
            color: var(--badge-approved-fg);
          }

          &.delta-negative {
            background-color: var(--badge-rejected-bg);
            color: var(--badge-rejected-fg);
          }

          &.delta-neutral {
            background-color: var(--badge-neutral-bg);
            color: var(--badge-neutral-fg);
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
  @Input() colorClass: 'blue' | 'green' | 'warn' = 'blue';
}

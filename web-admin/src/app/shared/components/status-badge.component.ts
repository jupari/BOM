import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { StatusBadgePipe } from '../pipes/status-badge.pipe';

@Component({
  selector: 'app-status-badge',
  standalone: true,
  imports: [CommonModule, MatIconModule, StatusBadgePipe],
  template: `
    <div class="status-badge" [ngStyle]="badgeStyles()">
      <mat-icon class="status-icon">{{ (status | statusBadge).icon }}</mat-icon>
      <span class="status-label">{{ (status | statusBadge).label }}</span>
    </div>
  `,
  styles: [`
    .status-badge {
      display: inline-flex;
      align-items: center;
      gap: 6px;
      padding: 6px 12px;
      border-radius: 20px;
      font-size: 13px;
      font-weight: 500;

      .status-icon {
        font-size: 16px;
        width: 16px;
        height: 16px;
      }

      .status-label {
        white-space: nowrap;
      }
    }
  `]
})
export class StatusBadgeComponent {
  @Input() status: string = 'DRAFT';

  badgeStyles() {
    const statusMap: any = {
      DRAFT: { color: '#6b7280', backgroundColor: '#f3f4f6' },
      SUBMITTED: { color: '#0284c7', backgroundColor: '#e0f2fe' },
      APPROVED: { color: '#16a34a', backgroundColor: '#dcfce7' },
      REJECTED: { color: '#dc2626', backgroundColor: '#fee2e2' }
    };

    return statusMap[this.status] || statusMap['DRAFT'];
  }
}

import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { StatusBadgePipe } from '../pipes/status-badge.pipe';
import { normalizeReportStatus } from '../utils/status.util';

@Component({
  selector: 'app-status-badge',
  standalone: true,
  imports: [CommonModule, MatIconModule, StatusBadgePipe],
  template: `
    <div class="badge" [ngClass]="'badge-' + getBadgeClass()">
      <mat-icon class="status-icon">{{ (status | statusBadge).icon }}</mat-icon>
      <span class="status-label">{{ (status | statusBadge).label }}</span>
    </div>
  `,
  styles: [`
    .badge {
      display: inline-flex;
      align-items: center;
      gap: 6px;
      padding: 4px 10px;
      border-radius: 6px;
      font-size: 12px;
      font-weight: 600;

      .status-icon {
        font-size: 14px;
        width: 14px;
        height: 14px;
      }

      .status-label {
        white-space: nowrap;
      }

      &.badge-pending {
        background-color: var(--badge-pending-bg);
        color: var(--badge-pending-fg);
      }

      &.badge-approved {
        background-color: var(--badge-approved-bg);
        color: var(--badge-approved-fg);
      }

      &.badge-rejected {
        background-color: var(--badge-rejected-bg);
        color: var(--badge-rejected-fg);
      }

      &.badge-neutral {
        background-color: var(--badge-neutral-bg);
        color: var(--badge-neutral-fg);
      }
    }
  `]
})
export class StatusBadgeComponent {
  @Input() status: string = 'DRAFT';

  getBadgeClass(): string {
    const classMap: Record<string, string> = {
      DRAFT: 'neutral',
      SUBMITTED: 'pending',
      PENDING: 'pending',
      APPROVED: 'approved',
      REJECTED: 'rejected'
    };
    return classMap[normalizeReportStatus(this.status)] || 'neutral';
  }
}

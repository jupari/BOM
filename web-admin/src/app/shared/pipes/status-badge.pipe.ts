import { Pipe, PipeTransform } from '@angular/core';
import { normalizeReportStatus } from '../utils/status.util';

export interface StatusConfig {
  label: string;
  color: string;
  backgroundColor: string;
  icon: string;
}

@Pipe({
  name: 'statusBadge',
  standalone: true
})
export class StatusBadgePipe implements PipeTransform {
  private statusMap: { [key: string]: StatusConfig } = {
    DRAFT: {
      label: 'Borrador',
      color: '#6b7280',
      backgroundColor: '#f3f4f6',
      icon: 'edit'
    },
    SUBMITTED: {
      label: 'Enviado',
      color: '#0284c7',
      backgroundColor: '#e0f2fe',
      icon: 'check_circle'
    },
    APPROVED: {
      label: 'Aprobado',
      color: '#16a34a',
      backgroundColor: '#dcfce7',
      icon: 'verified'
    },
    REJECTED: {
      label: 'Rechazado',
      color: '#dc2626',
      backgroundColor: '#fee2e2',
      icon: 'cancel'
    }
  };

  transform(status: string): StatusConfig {
    return this.statusMap[normalizeReportStatus(status)] || this.statusMap['DRAFT'];
  }
}

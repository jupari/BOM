import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { firstValueFrom } from 'rxjs';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { PortfolioService, InvoiceResponse, PortfolioPaymentResponse } from './portfolio.service';

type TabView = 'invoices' | 'payments';

@Component({
  selector: 'app-portfolio',
  standalone: true,
  imports: [
    CommonModule, CurrencyPipe, DatePipe,
    MatIconModule, MatSnackBarModule, MatProgressSpinnerModule,
  ],
  templateUrl: './portfolio.page.html',
})
export class PortfolioPage implements OnInit {
  private svc = inject(PortfolioService);
  private snackBar = inject(MatSnackBar);

  activeTab = signal<TabView>('invoices');
  invoices = signal<InvoiceResponse[]>([]);
  payments = signal<PortfolioPaymentResponse[]>([]);
  totalBalance = signal(0);
  totalCount = signal(0);
  loading = signal(false);
  statusFilter = signal('');

  overdueCount = computed(() =>
    this.invoices().filter(i => i.status === 'Overdue').length
  );
  pendingBalance = computed(() =>
    this.invoices()
      .filter(i => i.status !== 'Paid')
      .reduce((s, i) => s + i.balance, 0)
  );

  invoiceColumns = ['invoiceNumber', 'customerName', 'amount', 'balance', 'status', 'dueAt'];
  paymentColumns = ['invoiceNumber', 'customerName', 'amount', 'method', 'fieldAgentName', 'paidAt'];

  statusOptions = [
    { value: '', label: 'Todos' },
    { value: 'Pending', label: 'Pendiente' },
    { value: 'PartiallyPaid', label: 'Parcial' },
    { value: 'Overdue', label: 'Vencida' },
    { value: 'Paid', label: 'Pagada' },
  ];

  async ngOnInit() {
    await this.loadInvoices();
  }

  async loadInvoices() {
    this.loading.set(true);
    try {
      const params: Record<string, any> = { pageSize: 100 };
      if (this.statusFilter()) params['status'] = this.statusFilter();
      const result = await firstValueFrom(this.svc.getInvoices(params));
      this.invoices.set(result.items);
      this.totalBalance.set(result.totalBalance);
      this.totalCount.set(result.totalCount);
    } catch {
      this.snackBar.open('Error cargando cartera', 'Cerrar', { duration: 3000 });
    } finally {
      this.loading.set(false);
    }
  }

  async loadPayments() {
    this.loading.set(true);
    try {
      const result = await firstValueFrom(this.svc.getPayments());
      this.payments.set(result);
    } catch {
      this.snackBar.open('Error cargando abonos', 'Cerrar', { duration: 3000 });
    } finally {
      this.loading.set(false);
    }
  }

  async switchTab(tab: TabView) {
    this.activeTab.set(tab);
    if (tab === 'invoices') await this.loadInvoices();
    else await this.loadPayments();
  }

  statusColor(status: string): string {
    const map: Record<string, string> = {
      Paid: 'green', PartiallyPaid: 'orange', Overdue: 'red', Pending: 'blue'
    };
    return map[status] ?? 'gray';
  }

  statusLabel(status: string): string {
    const map: Record<string, string> = {
      Paid: 'Pagada', PartiallyPaid: 'Parcial', Overdue: 'Vencida', Pending: 'Pendiente'
    };
    return map[status] ?? status;
  }

  invoiceStatusBadge(status: string): string {
    const base = 'px-2 py-0.5 rounded-full text-xs font-medium ';
    const map: Record<string, string> = {
      Paid: 'bg-green-100 text-green-700',
      PartiallyPaid: 'bg-orange-100 text-orange-700',
      Overdue: 'bg-red-100 text-red-700',
      Pending: 'bg-blue-100 text-blue-700',
    };
    return base + (map[status] ?? 'bg-gray-100 text-gray-600');
  }

  methodLabel(method: string): string {
    const map: Record<string, string> = {
      Cash: 'Efectivo', Check: 'Cheque', Transfer: 'Transferencia'
    };
    return map[method] ?? method;
  }
}

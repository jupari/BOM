import { Component, signal, computed, inject, OnInit } from '@angular/core';
import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { OrdersService, OrderResponse, VisitEvidenceResponse } from './orders.service';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [
    CommonModule,
    CurrencyPipe,
    DatePipe,
    MatIconModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
  ],
  templateUrl: './orders.page.html',
})
export class OrdersPage implements OnInit {
  private service = inject(OrdersService);
  private snackBar = inject(MatSnackBar);

  ordersSignal = signal<OrderResponse[]>([]);
  loadingSignal = signal(false);
  selectedStatus = signal<string>('');
  selectedOrder = signal<OrderResponse | null>(null);
  evidenceSignal = signal<VisitEvidenceResponse[]>([]);
  loadingEvidence = signal(false);
  fromDate = signal<string>('');
  toDate = signal<string>('');

  displayedColumns = ['customer', 'agent', 'items', 'total', 'status', 'date', 'actions'];

  statusOptions = [
    { value: '', label: 'Todos' },
    { value: 'Draft', label: 'Borrador' },
    { value: 'Confirmed', label: 'Confirmado' },
    { value: 'Delivered', label: 'Entregado' },
    { value: 'Cancelled', label: 'Cancelado' },
  ];

  statusBadgeClass(status: string): string {
    const base = 'px-2 py-0.5 rounded-full text-xs font-medium ';
    const map: Record<string, string> = {
      Draft: 'bg-gray-100 text-gray-600',
      Confirmed: 'bg-blue-100 text-blue-700',
      Delivered: 'bg-green-100 text-green-700',
      Cancelled: 'bg-red-100 text-red-600',
    };
    return base + (map[status] ?? 'bg-gray-100 text-gray-600');
  }

  filteredOrders = computed(() => {
    const status = this.selectedStatus();
    const all = this.ordersSignal();
    return status ? all.filter(o => o.status === status) : all;
  });

  ngOnInit() {
    this.loadOrders();
  }

  loadOrders() {
    this.loadingSignal.set(true);
    this.service.getOrders({
      pageSize: 100,
      fromDate: this.fromDate() || undefined,
      toDate: this.toDate() || undefined,
    }).subscribe({
      next: res => {
        this.ordersSignal.set(res.items);
        this.loadingSignal.set(false);
      },
      error: () => this.loadingSignal.set(false),
    });
  }

  clearDateFilter() {
    this.fromDate.set('');
    this.toDate.set('');
    this.loadOrders();
  }

  selectOrder(order: OrderResponse) {
    this.selectedOrder.set(order);
    this.evidenceSignal.set([]);
    if (order.visitId) {
      this.loadingEvidence.set(true);
      this.service.getVisitEvidence(order.visitId).subscribe({
        next: ev => {
          this.evidenceSignal.set(ev);
          this.loadingEvidence.set(false);
        },
        error: () => this.loadingEvidence.set(false),
      });
    }
  }

  closeDetail() {
    this.selectedOrder.set(null);
    this.evidenceSignal.set([]);
  }

  updateStatus(order: OrderResponse, status: string) {
    this.service.updateStatus(order.id, status).subscribe({
      next: updated => {
        this.ordersSignal.update(list =>
          list.map(o => o.id === updated.id ? updated : o)
        );
        if (this.selectedOrder()?.id === updated.id) {
          this.selectedOrder.set(updated);
        }
        this.snackBar.open('Estado actualizado', 'Cerrar', { duration: 3000 });
      },
      error: () =>
        this.snackBar.open('Error al actualizar estado', 'Cerrar', { duration: 3000 }),
    });
  }

  statusLabel(status: string): string {
    const map: Record<string, string> = {
      Draft: 'Borrador', Confirmed: 'Confirmado',
      Delivered: 'Entregado', Cancelled: 'Cancelado',
    };
    return map[status] ?? status;
  }

  statusColor(status: string): string {
    const map: Record<string, string> = {
      Draft: 'accent', Confirmed: 'primary',
      Delivered: '', Cancelled: 'warn',
    };
    return map[status] ?? '';
  }

  nextStatuses(status: string): { value: string; label: string }[] {
    const transitions: Record<string, { value: string; label: string }[]> = {
      Draft: [{ value: 'Confirmed', label: 'Confirmar' }, { value: 'Cancelled', label: 'Cancelar' }],
      Confirmed: [{ value: 'Delivered', label: 'Marcar entregado' }, { value: 'Cancelled', label: 'Cancelar' }],
    };
    return transitions[status] ?? [];
  }
}

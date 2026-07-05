import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CustomersService, Customer, CreateCustomerRequest } from './customers.service';
import { CurrencyFormatPipe } from '../../shared/pipes/currency-format.pipe';
import { UsersService, User } from '../users/users.service';

@Component({
  selector: 'app-customers',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, CurrencyFormatPipe],
  templateUrl: './customers.page.html'
})
export class CustomersPage {
  private customersService = inject(CustomersService);
  private usersService = inject(UsersService);
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);

  private customersSignal = signal<Customer[]>([]);
  private loadingSignal = signal(false);
  private totalCountSignal = signal(0);
  private pageSignal = signal(1);
  private showFormSignal = signal(false);
  private editingSignal = signal<Customer | null>(null);
  private fieldAgentsSignal = signal<User[]>([]);

  customers = this.customersSignal.asReadonly();
  loading = this.loadingSignal.asReadonly();
  totalCount = this.totalCountSignal.asReadonly();
  page = this.pageSignal.asReadonly();
  showForm = this.showFormSignal.asReadonly();
  editing = this.editingSignal.asReadonly();
  fieldAgents = this.fieldAgentsSignal.asReadonly();

  pageSize = 20;

  form: FormGroup = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(2)]],
    documentNumber: [''],
    address: [''],
    phone: [''],
    contactEmail: ['', Validators.email],
    zone: [''],
    assignedAgentId: [''],
    isActive: [true]
  });

  constructor() {
    this.loadCustomers();
    this.loadFieldAgents();
  }

  loadFieldAgents() {
    this.usersService.getFieldAgents().subscribe({
      next: (agents) => this.fieldAgentsSignal.set(agents)
    });
  }

  loadCustomers() {
    this.loadingSignal.set(true);
    this.customersService.getCustomers(this.page(), this.pageSize).subscribe({
      next: (res) => {
        this.customersSignal.set(res.items);
        this.totalCountSignal.set(res.totalCount);
        this.loadingSignal.set(false);
      },
      error: () => {
        this.snackBar.open('Error al cargar clientes', 'Cerrar', { duration: 5000 });
        this.loadingSignal.set(false);
      }
    });
  }

  openCreate() {
    this.editingSignal.set(null);
    this.form.reset({ isActive: true });
    this.showFormSignal.set(true);
  }

  openEdit(customer: Customer) {
    this.editingSignal.set(customer);
    this.form.patchValue(customer);
    this.showFormSignal.set(true);
  }

  closeForm() {
    this.showFormSignal.set(false);
    this.editingSignal.set(null);
  }

  save() {
    if (this.form.invalid) return;
    const value = { ...this.form.value, assignedAgentId: this.form.value.assignedAgentId || undefined };
    const editing = this.editing();

    if (editing) {
      this.customersService.updateCustomer(editing.id, value).subscribe({
        next: (updated) => {
          this.customersSignal.update(list =>
            list.map(c => c.id === updated.id ? updated : c)
          );
          this.closeForm();
          this.snackBar.open('Cliente actualizado', 'Ok', { duration: 3000 });
        },
        error: () =>
          this.snackBar.open('Error al actualizar cliente', 'Cerrar', { duration: 5000 })
      });
    } else {
      const request: CreateCustomerRequest = value;
      this.customersService.createCustomer(request).subscribe({
        next: (created) => {
          this.customersSignal.update(list => [created, ...list]);
          this.totalCountSignal.update(n => n + 1);
          this.closeForm();
          this.snackBar.open('Cliente creado', 'Ok', { duration: 3000 });
        },
        error: () =>
          this.snackBar.open('Error al crear cliente', 'Cerrar', { duration: 5000 })
      });
    }
  }

  deleteCustomer(customer: Customer) {
    if (!confirm(`¿Eliminar cliente "${customer.name}"?`)) return;
    this.customersService.deleteCustomer(customer.id).subscribe({
      next: () => {
        this.customersSignal.update(list => list.filter(c => c.id !== customer.id));
        this.totalCountSignal.update(n => n - 1);
        this.snackBar.open('Cliente eliminado', 'Ok', { duration: 3000 });
      },
      error: () =>
        this.snackBar.open('Error al eliminar cliente', 'Cerrar', { duration: 5000 })
    });
  }

  changePage(delta: number) {
    this.pageSignal.update(p => Math.max(1, p + delta));
    this.loadCustomers();
  }

  get totalPages() {
    return Math.ceil(this.totalCount() / this.pageSize);
  }
}

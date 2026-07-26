import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { FieldAgentsService, FieldAgent, CreateFieldAgentRequest } from './field-agents.service';
import { businessNameValidator, phoneNumberValidator, strictEmailValidator } from '../../shared/validators/customer.validators';
import { CountryCodePickerComponent } from '../../shared/components/country-code-picker/country-code-picker.component';
import { splitPhone, combinePhone } from '../../shared/utils/phone.util';

export interface ColumnDef {
  key: string;
  label: string;
  filterParam?: string;
  filterType?: 'text' | 'select';
  align?: 'left' | 'center';
  selectOptions?: { value: string; label: string }[];
}

@Component({
  selector: 'app-field-agents',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, CountryCodePickerComponent],
  templateUrl: './field-agents.page.html'
})
export class FieldAgentsPage {
  private fieldAgentsService = inject(FieldAgentsService);
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);

  private agentsSignal = signal<FieldAgent[]>([]);
  private loadingSignal = signal(false);
  private totalCountSignal = signal(0);
  private pageSignal = signal(1);
  private showFormSignal = signal(false);
  private editingSignal = signal<FieldAgent | null>(null);
  private filterValues = signal<Record<string, string>>({});

  agents = this.agentsSignal.asReadonly();
  loading = this.loadingSignal.asReadonly();
  totalCount = this.totalCountSignal.asReadonly();
  page = this.pageSignal.asReadonly();
  showForm = this.showFormSignal.asReadonly();
  editing = this.editingSignal.asReadonly();
  filters = this.filterValues.asReadonly();

  pageSize = 20;

  readonly columns: ColumnDef[] = [
    { key: 'name', label: 'Nombre', filterParam: 'name' },
    { key: 'email', label: 'Email', filterParam: 'email' },
    { key: 'phone', label: 'Teléfono' },
    { key: 'zone', label: 'Zona', filterParam: 'zone' },
    {
      key: 'isActive', label: 'Estado', filterParam: 'isActive',
      filterType: 'select', align: 'center',
      selectOptions: [
        { value: '', label: 'Todos' },
        { value: 'true', label: 'Activos' },
        { value: 'false', label: 'Inactivos' }
      ]
    },
  ];

  form: FormGroup = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(256), businessNameValidator()]],
    email: ['', [Validators.required, strictEmailValidator()]],
    phoneCountryCode: ['+57'],
    phoneNumber: ['', [phoneNumberValidator()]],
    zone: ['']
  });

  constructor() {
    this.loadAgents();

    this.form.get('phoneCountryCode')?.valueChanges.subscribe(() => {
      this.form.get('phoneNumber')?.updateValueAndValidity();
    });
  }

  loadAgents() {
    this.loadingSignal.set(true);
    const f = this.filters();
    const isActive = f['isActive'] === 'true' ? true : f['isActive'] === 'false' ? false : undefined;

    this.fieldAgentsService.getFieldAgents(
      this.page(), this.pageSize,
      f['name'] || undefined, f['email'] || undefined, f['zone'] || undefined, isActive
    ).subscribe({
      next: (res) => {
        this.agentsSignal.set(res.items);
        this.totalCountSignal.set(res.totalCount);
        this.loadingSignal.set(false);
      },
      error: () => {
        this.snackBar.open('Error al cargar vendedores', 'Cerrar', { duration: 5000 });
        this.loadingSignal.set(false);
      }
    });
  }

  applyTextFilter(param: string, value: string) {
    this.filterValues.update(f => ({ ...f, [param]: value.trim() }));
    this.pageSignal.set(1);
    this.loadAgents();
  }

  setFilter(param: string, value: string) {
    this.filterValues.update(f => ({ ...f, [param]: value }));
    this.pageSignal.set(1);
    this.loadAgents();
  }

  get hasActiveFilters() {
    return Object.values(this.filters()).some(v => v !== '');
  }

  clearFilters() {
    this.filterValues.set({});
    this.pageSignal.set(1);
    this.loadAgents();
  }

  openCreate() {
    this.editingSignal.set(null);
    this.form.reset({ phoneCountryCode: '+57' });
    this.form.get('email')?.enable();
    this.showFormSignal.set(true);
  }

  openEdit(agent: FieldAgent) {
    this.editingSignal.set(agent);
    const { code, number } = splitPhone(agent.phone);
    this.form.patchValue({
      name: agent.name,
      email: agent.email,
      zone: agent.zone,
      phoneCountryCode: code,
      phoneNumber: number
    });
    this.form.get('email')?.disable();
    this.showFormSignal.set(true);
  }

  closeForm() {
    this.showFormSignal.set(false);
    this.editingSignal.set(null);
  }

  fieldError(name: string): string | null {
    const control = this.form.get(name);
    if (!control || !control.touched || control.valid) return null;
    const errors = control.errors;
    if (!errors) return null;

    if (errors['required']) return 'Este campo es obligatorio';
    if (errors['minlength']) return `Debe tener al menos ${errors['minlength'].requiredLength} caracteres`;
    if (errors['maxlength']) return `No puede exceder ${errors['maxlength'].requiredLength} caracteres`;

    const customMessage = errors['businessName'] ?? errors['phone'] ?? errors['email'];
    return customMessage ?? 'Valor inválido';
  }

  save() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { phoneCountryCode, phoneNumber, name, email, zone } = this.form.getRawValue();
    const phone = combinePhone(phoneCountryCode, phoneNumber);
    const editing = this.editing();

    if (editing) {
      this.fieldAgentsService.updateFieldAgent(editing.id, { name, phone: phone || undefined, zone: zone || undefined }).subscribe({
        next: (updated) => {
          this.agentsSignal.update(list => list.map(a => a.id === updated.id ? updated : a));
          this.closeForm();
          this.snackBar.open('Vendedor actualizado', 'Ok', { duration: 3000 });
        },
        error: (err) => this.snackBar.open(err.error?.error || 'Error al actualizar vendedor', 'Cerrar', { duration: 5000 })
      });
    } else {
      const request: CreateFieldAgentRequest = { name, email, phone: phone || undefined, zone: zone || undefined };
      this.fieldAgentsService.createFieldAgent(request).subscribe({
        next: (created) => {
          this.agentsSignal.update(list => [created, ...list]);
          this.totalCountSignal.update(n => n + 1);
          this.closeForm();
          this.snackBar.open('Vendedor creado. Se envió una contraseña temporal por email.', 'Ok', { duration: 5000 });
        },
        error: (err) => this.snackBar.open(err.error?.error || 'Error al crear vendedor', 'Cerrar', { duration: 5000 })
      });
    }
  }

  toggleStatus(agent: FieldAgent) {
    const action = agent.isActive
      ? this.fieldAgentsService.deactivate(agent.id)
      : this.fieldAgentsService.activate(agent.id);

    action.subscribe({
      next: (updated) => {
        this.agentsSignal.update(list => list.map(a => a.id === updated.id ? updated : a));
        this.snackBar.open(agent.isActive ? 'Vendedor desactivado' : 'Vendedor activado', 'Ok', { duration: 3000 });
      },
      error: () => this.snackBar.open('Error al cambiar el estado', 'Cerrar', { duration: 5000 })
    });
  }

  goToPage(n: number) {
    const clamped = Math.max(1, Math.min(n, this.totalPages));
    if (clamped === this.page()) return;
    this.pageSignal.set(clamped);
    this.loadAgents();
  }

  changePage(delta: number) {
    this.goToPage(this.page() + delta);
  }

  get totalPages() {
    return Math.max(1, Math.ceil(this.totalCount() / this.pageSize));
  }

  get visiblePages(): number[] {
    const total = this.totalPages;
    const current = this.page();
    if (total <= 7) return Array.from({ length: total }, (_, i) => i + 1);
    const pages = new Set<number>([1, total, current]);
    if (current > 1) pages.add(current - 1);
    if (current < total) pages.add(current + 1);
    return Array.from(pages).sort((a, b) => a - b);
  }

  get rangeStart() {
    return this.totalCount() === 0 ? 0 : (this.page() - 1) * this.pageSize + 1;
  }

  get rangeEnd() {
    return Math.min(this.page() * this.pageSize, this.totalCount());
  }
}

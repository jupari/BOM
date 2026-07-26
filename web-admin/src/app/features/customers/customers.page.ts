import { Component, signal, inject, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CustomersService, Customer, CreateCustomerRequest } from './customers.service';
import { FieldAgentsService, FieldAgent } from '../field-agents/field-agents.service';
import { CustomerTypesStore } from '../customer-types/customer-types.store';
import {
  businessNameValidator,
  documentNumberValidator,
  phoneNumberValidator,
  strictEmailValidator,
  addressValidator,
  formatColombianAddress
} from '../../shared/validators/customer.validators';
import { GooglePlaceAutocompleteDirective, PlaceSelectedEvent } from '../../shared/directives/google-place-autocomplete.directive';
import { CountryCodePickerComponent } from '../../shared/components/country-code-picker/country-code-picker.component';
import { SearchableSelectComponent, SearchableSelectOption } from '../../shared/components/searchable-select/searchable-select.component';
import { splitPhone, combinePhone } from '../../shared/utils/phone.util';
import { environment } from '../../../environments/environment';

export interface ColumnDef {
  key: string;
  label: string;
  filterParam?: string;
  filterType?: 'text' | 'select';
  align?: 'left' | 'center';
  selectOptions?: { value: string; label: string }[];
}

@Component({
  selector: 'app-customers',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule, GooglePlaceAutocompleteDirective, CountryCodePickerComponent, SearchableSelectComponent],
  templateUrl: './customers.page.html'
})
export class CustomersPage {
  private customersService = inject(CustomersService);
  private fieldAgentsService = inject(FieldAgentsService);
  private customerTypesStore = inject(CustomerTypesStore);
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);

  private customersSignal = signal<Customer[]>([]);
  private loadingSignal = signal(false);
  private totalCountSignal = signal(0);
  private pageSignal = signal(1);
  private showFormSignal = signal(false);
  private editingSignal = signal<Customer | null>(null);
  private fieldAgentsSignal = signal<FieldAgent[]>([]);
  private filterValues = signal<Record<string, string>>({});

  customers = this.customersSignal.asReadonly();
  loading = this.loadingSignal.asReadonly();
  totalCount = this.totalCountSignal.asReadonly();
  page = this.pageSignal.asReadonly();
  showForm = this.showFormSignal.asReadonly();
  editing = this.editingSignal.asReadonly();
  fieldAgents = this.fieldAgentsSignal.asReadonly();
  filters = this.filterValues.asReadonly();

  agentOptions = computed<SearchableSelectOption[]>(() =>
    this.fieldAgents().map(agent => ({ value: agent.id, label: agent.name, sublabel: agent.zone }))
  );

  // All types (active + inactive) so filtering/editing never hides a customer's current value.
  customerTypeOptions = computed(() =>
    this.customerTypesStore.types().map(t => ({ value: t.name, label: t.label, isActive: t.isActive }))
  );

  pageSize = 20;
  readonly addressAutocompleteEnabled = !!environment.googleMapsApiKey;

  columns = computed<ColumnDef[]>(() => [
    { key: 'name',              label: 'Nombre',    filterParam: 'name' },
    { key: 'documentNumber',    label: 'Documento', filterParam: 'documentNumber' },
    { key: 'phone',             label: 'Teléfono',  filterParam: 'phone' },
    { key: 'zone',              label: 'Zona',      filterParam: 'zone' },
    {
      key: 'type', label: 'Tipo', filterParam: 'type',
      filterType: 'select',
      selectOptions: [
        { value: '', label: 'Todos' },
        ...this.customerTypeOptions().map(t => ({ value: t.value, label: t.label }))
      ]
    },
    { key: 'assignedAgentName', label: 'Agente',    filterParam: 'agentName' },
    {
      key: 'isActive', label: 'Estado', filterParam: 'isActive',
      filterType: 'select', align: 'center',
      selectOptions: [
        { value: '', label: 'Todos' },
        { value: 'true', label: 'Activos' },
        { value: 'false', label: 'Inactivos' }
      ]
    },
  ]);

  form: FormGroup = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(256), businessNameValidator()]],
    documentNumber: ['', [documentNumberValidator()]],
    address: ['', [Validators.maxLength(500), addressValidator()]],
    latitude: [null],
    longitude: [null],
    phoneCountryCode: ['+57'],
    phoneNumber: ['', [phoneNumberValidator()]],
    contactEmail: ['', [strictEmailValidator()]],
    zone: [''],
    type: ['', Validators.required],
    assignedAgentId: [''],
    isActive: [true]
  });

  constructor() {
    this.loadCustomers();
    this.loadFieldAgents();
    this.customerTypesStore.load();

    // Re-validate the local number whenever the country changes (e.g. +57 -> +1 relaxes the format).
    this.form.get('phoneCountryCode')?.valueChanges.subscribe(() => {
      this.form.get('phoneNumber')?.updateValueAndValidity();
    });
  }

  loadFieldAgents() {
    this.fieldAgentsService.getFieldAgents(1, 200, undefined, undefined, undefined, true).subscribe({
      next: (res) => this.fieldAgentsSignal.set(res.items)
    });
  }

  loadCustomers() {
    this.loadingSignal.set(true);
    const f = this.filters();
    const isActive = f['isActive'] === 'true' ? true : f['isActive'] === 'false' ? false : undefined;
    this.customersService.getCustomers(
      this.page(), this.pageSize, isActive,
      f['zone'] || undefined,
      f['name'] || undefined,
      f['documentNumber'] || undefined,
      f['phone'] || undefined,
      f['agentName'] || undefined,
      f['type'] || undefined
    ).subscribe({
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

  applyTextFilter(param: string, value: string) {
    this.filterValues.update(f => ({ ...f, [param]: value.trim() }));
    this.pageSignal.set(1);
    this.loadCustomers();
  }

  setFilter(param: string, value: string) {
    this.filterValues.update(f => ({ ...f, [param]: value }));
    this.pageSignal.set(1);
    this.loadCustomers();
  }

  typeLabel(value: string): string {
    return this.customerTypesStore.getLabel(value);
  }

  get hasActiveFilters() {
    return Object.values(this.filters()).some(v => v !== '');
  }

  clearFilters() {
    this.filterValues.set({});
    this.pageSignal.set(1);
    this.loadCustomers();
  }

  openCreate() {
    this.editingSignal.set(null);
    this.form.reset({ isActive: true, phoneCountryCode: '+57', type: '' });
    this.showFormSignal.set(true);
  }

  openEdit(customer: Customer) {
    this.editingSignal.set(customer);
    const { code, number } = splitPhone(customer.phone);
    this.form.patchValue({ ...customer, phoneCountryCode: code, phoneNumber: number });
    this.showFormSignal.set(true);
  }

  closeForm() {
    this.showFormSignal.set(false);
    this.editingSignal.set(null);
  }

  onAddressSelected(event: PlaceSelectedEvent) {
    this.form.patchValue({
      address: event.formattedAddress,
      latitude: event.latitude,
      longitude: event.longitude
    });
  }

  onAddressBlur() {
    const control = this.form.get('address');
    if (!control || !control.value) return;
    const formatted = formatColombianAddress(control.value);
    if (formatted !== control.value) control.setValue(formatted);
  }

  fieldError(name: string): string | null {
    const control = this.form.get(name);
    if (!control || !control.touched || control.valid) return null;
    const errors = control.errors;
    if (!errors) return null;

    if (errors['required']) return 'Este campo es obligatorio';
    if (errors['minlength']) return `Debe tener al menos ${errors['minlength'].requiredLength} caracteres`;
    if (errors['maxlength']) return `No puede exceder ${errors['maxlength'].requiredLength} caracteres`;

    const customMessage = errors['businessName'] ?? errors['documentNumber'] ?? errors['phone'] ?? errors['email'] ?? errors['address'];
    return customMessage ?? 'Valor inválido';
  }

  save() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const { phoneCountryCode, phoneNumber, assignedAgentId, ...rest } = this.form.value;
    const value = {
      ...rest,
      phone: combinePhone(phoneCountryCode, phoneNumber),
      assignedAgentId: assignedAgentId || undefined
    };
    const editing = this.editing();

    if (editing) {
      this.customersService.updateCustomer(editing.id, value).subscribe({
        next: (updated) => {
          this.customersSignal.update(list => list.map(c => c.id === updated.id ? updated : c));
          this.closeForm();
          this.snackBar.open('Cliente actualizado', 'Ok', { duration: 3000 });
        },
        error: (err) => this.snackBar.open(err.error?.error || 'Error al actualizar cliente', 'Cerrar', { duration: 5000 })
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
        error: (err) => this.snackBar.open(err.error?.error || 'Error al crear cliente', 'Cerrar', { duration: 5000 })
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
      error: () => this.snackBar.open('Error al eliminar cliente', 'Cerrar', { duration: 5000 })
    });
  }

  goToPage(n: number) {
    const clamped = Math.max(1, Math.min(n, this.totalPages));
    if (clamped === this.page()) return;
    this.pageSignal.set(clamped);
    this.loadCustomers();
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

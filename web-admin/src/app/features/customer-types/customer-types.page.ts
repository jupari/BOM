import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CustomerTypesService, CustomerType } from './customer-types.service';
import { CustomerTypesStore } from './customer-types.store';

@Component({
  selector: 'app-customer-types',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './customer-types.page.html'
})
export class CustomerTypesPage {
  private customerTypesService = inject(CustomerTypesService);
  private customerTypesStore = inject(CustomerTypesStore);
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);

  private loadingSignal = signal(false);
  private editingSignal = signal<string | null>(null);
  private addingSignal = signal(false);

  loading = this.loadingSignal.asReadonly();
  editing = this.editingSignal.asReadonly();
  adding = this.addingSignal.asReadonly();

  types = this.customerTypesStore.types;

  editForms: { [key: string]: FormGroup } = {};
  newForm!: FormGroup;

  constructor() {
    this.loadTypes();
  }

  loadTypes() {
    this.loadingSignal.set(true);
    this.customerTypesService.getCustomerTypes().subscribe({
      next: (types) => {
        this.customerTypesStore.set(types);
        this.initEditForms(types);
        this.loadingSignal.set(false);
      },
      error: () => {
        this.snackBar.open('Error al cargar tipos de cliente', 'Cerrar', { duration: 5000 });
        this.loadingSignal.set(false);
      }
    });
  }

  initEditForms(types: CustomerType[]) {
    this.editForms = {};
    types.forEach(type => {
      this.editForms[type.id] = this.fb.group({
        label: [type.label, [Validators.required, Validators.maxLength(100)]],
        isActive: [type.isActive]
      });
    });
  }

  // ── Add ──────────────────────────────────────────────────────────────────

  startAdd() {
    this.editingSignal.set(null);
    this.addingSignal.set(true);
    this.newForm = this.fb.group({
      name: ['', [Validators.required, Validators.maxLength(50), Validators.pattern(/^[A-Z0-9_]+$/)]],
      label: ['', [Validators.required, Validators.maxLength(100)]]
    });
  }

  cancelAdd() {
    this.addingSignal.set(false);
  }

  saveNew() {
    if (this.newForm.invalid) return;

    this.customerTypesService.createCustomerType(this.newForm.value).subscribe({
      next: (created) => {
        this.customerTypesStore.add(created);
        this.editForms[created.id] = this.fb.group({
          label: [created.label, [Validators.required, Validators.maxLength(100)]],
          isActive: [created.isActive]
        });
        this.addingSignal.set(false);
        this.snackBar.open('Tipo de cliente creado', 'Ok', { duration: 3000 });
      },
      error: (err) => {
        const msg = err?.error?.error ?? 'Error al crear tipo de cliente';
        this.snackBar.open(msg, 'Cerrar', { duration: 5000 });
      }
    });
  }

  // ── Edit ─────────────────────────────────────────────────────────────────

  startEdit(type: CustomerType) {
    this.addingSignal.set(false);
    this.editingSignal.set(type.id);
  }

  cancelEdit(typeId: string) {
    this.editingSignal.set(null);
    const original = this.types().find(t => t.id === typeId);
    if (original) {
      this.editForms[typeId].reset({
        label: original.label,
        isActive: original.isActive
      });
    }
  }

  saveEdit(type: CustomerType) {
    const form = this.editForms[type.id];
    if (form.invalid) return;

    this.customerTypesService.updateCustomerType(type.id, form.value).subscribe({
      next: (updated) => {
        this.customerTypesStore.update(updated);
        this.editingSignal.set(null);
        this.snackBar.open('Tipo de cliente actualizado', 'Ok', { duration: 3000 });
      },
      error: () => {
        this.snackBar.open('Error al actualizar tipo de cliente', 'Cerrar', { duration: 5000 });
      }
    });
  }
}

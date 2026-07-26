import { Component, signal, inject, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatDialog } from '@angular/material/dialog';
import { PoliciesService, Policy } from './policies.service';
import { CategoriesStore } from '../categories/categories.store';
import { CategoryLabelPipe } from '../../shared/pipes/category-label.pipe';
import { CurrencyFormatPipe } from '../../shared/pipes/currency-format.pipe';

interface CategoryRow {
  category: string;
  policy: Policy | null;
}

@Component({
  selector: 'app-policies',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterModule,
    CategoryLabelPipe,
    CurrencyFormatPipe
  ],
  templateUrl: './policies.page.html'
})
export class PoliciesPage {
  private policiesService = inject(PoliciesService);
  private categoriesStore = inject(CategoriesStore);
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);
  private dialog = inject(MatDialog);

  private policiesSignal = signal<Policy[]>([]);
  private loadingSignal = signal(false);
  private editingSignal = signal<string | null>(null);
  private addingCategorySignal = signal<string | null>(null);

  policies = this.policiesSignal.asReadonly();
  loading = this.loadingSignal.asReadonly();
  editing = this.editingSignal.asReadonly();
  addingCategory = this.addingCategorySignal.asReadonly();
  categoriesLoadError = this.categoriesStore.loadError;

  categoriesWithPolicies = computed<CategoryRow[]>(() => {
    const policiesMap = new Map(this.policies().map(p => [p.category, p]));
    return this.categoriesStore.activeCategories().map(cat => ({
      category: cat.name,
      policy: policiesMap.get(cat.name) ?? null
    }));
  });

  editForms: { [key: string]: FormGroup } = {};
  newPolicyForm!: FormGroup;

  constructor() {
    this.categoriesStore.load();
    this.loadPolicies();
  }

  reloadCategories() {
    this.categoriesStore.reload();
  }

  loadPolicies() {
    this.loadingSignal.set(true);
    this.policiesService.getPolicies().subscribe({
      next: (policies) => {
        this.policiesSignal.set(policies);
        this.initEditForms();
        this.loadingSignal.set(false);
      },
      error: () => {
        this.snackBar.open('Error al cargar políticas', 'Cerrar', { duration: 5000 });
        this.loadingSignal.set(false);
      }
    });
  }

  initEditForms() {
    this.policies().forEach(policy => {
      this.editForms[policy.id] = this.fb.group({
        maxDailyAmount: [policy.maxDailyAmount, [Validators.required, Validators.min(0.01)]],
        maxPerExpense: [policy.maxPerExpense, [Validators.required, Validators.min(0.01)]],
        requiresReceiptAbove: [policy.requiresReceiptAbove, [Validators.required, Validators.min(0)]]
      });
    });
  }

  // ── Add ──────────────────────────────────────────────────────────────────

  startAdd(category: string) {
    this.editingSignal.set(null);
    this.addingCategorySignal.set(category);
    this.newPolicyForm = this.fb.group({
      maxDailyAmount: [null, [Validators.required, Validators.min(0.01)]],
      maxPerExpense: [null, [Validators.required, Validators.min(0.01)]],
      requiresReceiptAbove: [null, [Validators.required, Validators.min(0)]]
    });
  }

  cancelAdd() {
    this.addingCategorySignal.set(null);
  }

  saveNew(category: string) {
    if (this.newPolicyForm.invalid) return;

    const request = { category, ...this.newPolicyForm.value };
    this.policiesService.createPolicy(request).subscribe({
      next: (created) => {
        this.policiesSignal.update(p => [...p, created]);
        this.editForms[created.id] = this.fb.group({
          maxDailyAmount: [created.maxDailyAmount, [Validators.required, Validators.min(0)]],
          maxPerExpense: [created.maxPerExpense, [Validators.required, Validators.min(0)]],
          requiresReceiptAbove: [created.requiresReceiptAbove, [Validators.required, Validators.min(0)]]
        });
        this.addingCategorySignal.set(null);
        this.snackBar.open('Política creada', 'Ok', { duration: 3000 });
      },
      error: () => {
        this.snackBar.open('Error al crear política', 'Cerrar', { duration: 5000 });
      }
    });
  }

  // ── Edit ─────────────────────────────────────────────────────────────────

  startEdit(policy: Policy) {
    this.addingCategorySignal.set(null);
    this.editingSignal.set(policy.id);
  }

  cancelEdit(policyId: string) {
    this.editingSignal.set(null);
    const original = this.policies().find(p => p.id === policyId);
    if (original) {
      this.editForms[policyId].reset({
        maxDailyAmount: original.maxDailyAmount,
        maxPerExpense: original.maxPerExpense,
        requiresReceiptAbove: original.requiresReceiptAbove
      });
    }
  }

  saveEdit(policy: Policy) {
    const form = this.editForms[policy.id];
    if (form.invalid) return;

    this.policiesService.updatePolicy(policy.id, form.value).subscribe({
      next: (updated) => {
        this.policiesSignal.update(policies => {
          const list = [...policies];
          const index = list.findIndex(p => p.id === updated.id);
          if (index >= 0) list[index] = updated;
          return list;
        });
        this.editingSignal.set(null);
        this.snackBar.open('Política actualizada', 'Ok', { duration: 3000 });
      },
      error: () => {
        this.snackBar.open('Error al actualizar política', 'Cerrar', { duration: 5000 });
      }
    });
  }

  // ── Delete ───────────────────────────────────────────────────────────────

  deletePolicy(policy: Policy) {
    const label = this.categoriesStore.getLabel(policy.category);
    if (confirm(`¿Eliminar la política para "${label}"?`)) {
      this.policiesService.deletePolicy(policy.id).subscribe({
        next: () => {
          this.policiesSignal.update(p => p.filter(x => x.id !== policy.id));
          delete this.editForms[policy.id];
          this.snackBar.open('Política eliminada', 'Ok', { duration: 3000 });
        },
        error: () => {
          this.snackBar.open('Error al eliminar política', 'Cerrar', { duration: 5000 });
        }
      });
    }
  }
}

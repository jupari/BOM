import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CategoriesService, Category } from './categories.service';
import { CategoriesStore } from './categories.store';

@Component({
  selector: 'app-categories',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './categories.page.html'
})
export class CategoriesPage {
  private categoriesService = inject(CategoriesService);
  private categoriesStore = inject(CategoriesStore);
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);

  private loadingSignal = signal(false);
  private editingSignal = signal<string | null>(null);
  private addingSignal = signal(false);

  loading = this.loadingSignal.asReadonly();
  editing = this.editingSignal.asReadonly();
  adding = this.addingSignal.asReadonly();

  categories = this.categoriesStore.categories;

  editForms: { [key: string]: FormGroup } = {};
  newForm!: FormGroup;

  materialIcons = [
    'directions_car', 'restaurant', 'hotel', 'business', 'local_gas_station',
    'category', 'flight', 'phone', 'computer', 'medical_services',
    'school', 'shopping_cart', 'home', 'build', 'sports'
  ];

  constructor() {
    this.loadCategories();
  }

  loadCategories() {
    this.loadingSignal.set(true);
    this.categoriesService.getCategories().subscribe({
      next: (cats) => {
        this.categoriesStore.set(cats);
        this.initEditForms(cats);
        this.loadingSignal.set(false);
      },
      error: () => {
        this.snackBar.open('Error al cargar categorías', 'Cerrar', { duration: 5000 });
        this.loadingSignal.set(false);
      }
    });
  }

  initEditForms(cats: Category[]) {
    this.editForms = {};
    cats.forEach(cat => {
      this.editForms[cat.id] = this.fb.group({
        label: [cat.label, [Validators.required, Validators.maxLength(100)]],
        icon: [cat.icon, Validators.required],
        isActive: [cat.isActive]
      });
    });
  }

  // ── Add ──────────────────────────────────────────────────────────────────

  startAdd() {
    this.editingSignal.set(null);
    this.addingSignal.set(true);
    this.newForm = this.fb.group({
      name: ['', [Validators.required, Validators.maxLength(100), Validators.pattern(/^[A-Z0-9_]+$/)]],
      label: ['', [Validators.required, Validators.maxLength(100)]],
      icon: ['category', Validators.required]
    });
  }

  cancelAdd() {
    this.addingSignal.set(false);
  }

  saveNew() {
    if (this.newForm.invalid) return;

    this.categoriesService.createCategory(this.newForm.value).subscribe({
      next: (created) => {
        this.categoriesStore.add(created);
        this.editForms[created.id] = this.fb.group({
          label: [created.label, [Validators.required, Validators.maxLength(100)]],
          icon: [created.icon, Validators.required],
          isActive: [created.isActive]
        });
        this.addingSignal.set(false);
        this.snackBar.open('Categoría creada', 'Ok', { duration: 3000 });
      },
      error: (err) => {
        const msg = err?.error?.error ?? 'Error al crear categoría';
        this.snackBar.open(msg, 'Cerrar', { duration: 5000 });
      }
    });
  }

  // ── Edit ─────────────────────────────────────────────────────────────────

  startEdit(cat: Category) {
    this.addingSignal.set(false);
    this.editingSignal.set(cat.id);
  }

  cancelEdit(catId: string) {
    this.editingSignal.set(null);
    const original = this.categories().find(c => c.id === catId);
    if (original) {
      this.editForms[catId].reset({
        label: original.label,
        icon: original.icon,
        isActive: original.isActive
      });
    }
  }

  saveEdit(cat: Category) {
    const form = this.editForms[cat.id];
    if (form.invalid) return;

    this.categoriesService.updateCategory(cat.id, form.value).subscribe({
      next: (updated) => {
        this.categoriesStore.update(updated);
        this.editingSignal.set(null);
        this.snackBar.open('Categoría actualizada', 'Ok', { duration: 3000 });
      },
      error: () => {
        this.snackBar.open('Error al actualizar categoría', 'Cerrar', { duration: 5000 });
      }
    });
  }

  // ── Delete ───────────────────────────────────────────────────────────────

  deleteCategory(cat: Category) {
    if (confirm(`¿Eliminar la categoría "${cat.label}"? Los gastos existentes con esta categoría conservarán su código.`)) {
      this.categoriesService.deleteCategory(cat.id).subscribe({
        next: () => {
          this.categoriesStore.remove(cat.id);
          delete this.editForms[cat.id];
          this.snackBar.open('Categoría eliminada', 'Ok', { duration: 3000 });
        },
        error: () => {
          this.snackBar.open('Error al eliminar categoría', 'Cerrar', { duration: 5000 });
        }
      });
    }
  }
}

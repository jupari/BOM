import { Component, signal, inject, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormArray, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ProductsService, Product, CreateProductRequest, ProductCategory, ProductVariant } from './products.service';
import { CurrencyFormatPipe } from '../../shared/pipes/currency-format.pipe';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, CurrencyFormatPipe],
  templateUrl: './products.page.html'
})
export class ProductsPage {
  private productsService = inject(ProductsService);
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);

  private productsSignal = signal<Product[]>([]);
  private loadingSignal = signal(false);
  private totalCountSignal = signal(0);
  private pageSignal = signal(1);
  private showFormSignal = signal(false);
  private editingSignal = signal<Product | null>(null);
  private categoriesSignal = signal<ProductCategory[]>([]);
  private showCategoriesSignal = signal(false);
  private editingCategorySignal = signal<ProductCategory | null>(null);

  products = this.productsSignal.asReadonly();
  loading = this.loadingSignal.asReadonly();
  totalCount = this.totalCountSignal.asReadonly();
  page = this.pageSignal.asReadonly();
  showForm = this.showFormSignal.asReadonly();
  editing = this.editingSignal.asReadonly();
  categories = this.categoriesSignal.asReadonly();
  showCategories = this.showCategoriesSignal.asReadonly();
  editingCategory = this.editingCategorySignal.asReadonly();

  pageSize = 20;

  categoryForm: FormGroup = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(2)]],
    isActive: [true]
  });

  form: FormGroup = this.fb.group({
    sku: ['', [Validators.required, Validators.minLength(1)]],
    name: ['', [Validators.required, Validators.minLength(2)]],
    description: [''],
    price: [0, [Validators.required, Validators.min(0)]],
    categoryId: [null],
    stock: [null],
    isActive: [true],
    hasVariants: [false],
    options: [''],
    variants: this.fb.array([])
  });

  constructor() {
    this.loadCategories();
    this.loadProducts();
  }

  loadCategories() {
    this.productsService.getCategories().subscribe({
      next: (res) => this.categoriesSignal.set(res.items),
      error: () => this.snackBar.open('Error al cargar categorías', 'Cerrar', { duration: 3000 })
    });
  }

  loadProducts() {
    this.loadingSignal.set(true);
    this.productsService.getProducts(this.page(), this.pageSize).subscribe({
      next: (res) => {
        this.productsSignal.set(res.items);
        this.totalCountSignal.set(res.totalCount);
        this.loadingSignal.set(false);
      },
      error: () => {
        this.snackBar.open('Error al cargar productos', 'Cerrar', { duration: 5000 });
        this.loadingSignal.set(false);
      }
    });
  }

  get variantsArray() {
    return this.form.get('variants') as FormArray;
  }

  get optionsList(): string[] {
    const raw = this.form.get('options')?.value ?? '';
    return raw.split(',').map((o: string) => o.trim()).filter((o: string) => o);
  }

  setVariantAttribute(index: number, key: string, event: Event) {
    const value = (event.target as HTMLInputElement).value;
    const control = this.variantsArray.at(index).get('attributes');
    const current = { ...(control?.value ?? {}) };
    current[key] = value;
    control?.setValue(current);
  }

  openCreate() {
    this.editingSignal.set(null);
    this.form.reset({ price: 0, isActive: true, hasVariants: false, options: '', variants: [] });
    this.variantsArray.clear();
    this.showFormSignal.set(true);
  }

  openEdit(product: Product) {
    this.editingSignal.set(product);
    const variantsArray = this.variantsArray;
    variantsArray.clear();

    if (product.hasVariants && product.variants) {
      product.variants.forEach(v => {
        variantsArray.push(this.fb.group({
          id: [v.id],
          sku: [v.sku, Validators.required],
          price: [v.price, [Validators.required, Validators.min(0)]],
          stock: [v.stock],
          isActive: [v.isActive ?? true],
          attributes: [v.attributes]
        }));
      });
    }

    this.form.patchValue({
      sku: product.sku,
      name: product.name,
      description: product.description,
      price: product.price,
      categoryId: product.categoryId,
      stock: product.stock,
      isActive: product.isActive,
      hasVariants: product.hasVariants,
      options: product.options.join(', ')
    });
    this.showFormSignal.set(true);
  }

  closeForm() {
    this.showFormSignal.set(false);
    this.editingSignal.set(null);
  }

  save() {
    if (this.form.invalid) return;

    const formValue = this.form.value;
    const hasVariants = formValue.hasVariants;

    if (hasVariants && this.variantsArray.length === 0) {
      this.snackBar.open('Debe agregar al menos una variante', 'Cerrar', { duration: 3000 });
      return;
    }

    if (hasVariants) {
      const options = this.optionsList;
      const incomplete = (this.variantsArray.value as ProductVariant[]).some(v =>
        options.some(o => !v.attributes?.[o]?.trim())
      );
      if (incomplete) {
        this.snackBar.open('Complete el valor de cada opción para todas las variantes', 'Cerrar', { duration: 4000 });
        return;
      }
    }

    const request: CreateProductRequest = {
      sku: formValue.sku,
      name: formValue.name,
      description: formValue.description,
      price: formValue.price,
      categoryId: formValue.categoryId,
      stock: formValue.stock,
      hasVariants: hasVariants,
      options: hasVariants ? formValue.options.split(',').map((o: string) => o.trim()).filter((o: string) => o) : [],
      variants: hasVariants ? this.variantsArray.value : []
    };

    const editing = this.editing();
    if (editing) {
      this.productsService.updateProduct(editing.id, { ...request, isActive: formValue.isActive }).subscribe({
        next: (updated) => {
          this.productsSignal.update(list => list.map(p => p.id === updated.id ? updated : p));
          this.closeForm();
          this.snackBar.open('Producto actualizado', 'Ok', { duration: 3000 });
        },
        error: (err) => {
          const msg = err?.error?.error ?? 'Error al actualizar producto';
          this.snackBar.open(msg, 'Cerrar', { duration: 5000 });
        }
      });
    } else {
      this.productsService.createProduct(request).subscribe({
        next: (created) => {
          this.productsSignal.update(list => [created, ...list]);
          this.totalCountSignal.update(n => n + 1);
          this.closeForm();
          this.snackBar.open('Producto creado', 'Ok', { duration: 3000 });
        },
        error: (err) => {
          const msg = err?.error?.error ?? 'Error al crear producto';
          this.snackBar.open(msg, 'Cerrar', { duration: 5000 });
        }
      });
    }
  }

  addVariant() {
    const variant = this.fb.group({
      id: [null],
      sku: ['', Validators.required],
      price: [0, [Validators.required, Validators.min(0)]],
      stock: [null],
      isActive: [true],
      attributes: [{}]
    });
    this.variantsArray.push(variant);
  }

  removeVariant(index: number) {
    this.variantsArray.removeAt(index);
  }

  deleteProduct(product: Product) {
    if (!confirm(`¿Eliminar producto "${product.name}"?`)) return;
    this.productsService.deleteProduct(product.id).subscribe({
      next: () => {
        this.productsSignal.update(list => list.filter(p => p.id !== product.id));
        this.totalCountSignal.update(n => n - 1);
        this.snackBar.open('Producto eliminado', 'Ok', { duration: 3000 });
      },
      error: () =>
        this.snackBar.open('Error al eliminar producto', 'Cerrar', { duration: 5000 })
    });
  }

  changePage(delta: number) {
    this.pageSignal.update(p => Math.max(1, p + delta));
    this.loadProducts();
  }

  get totalPages() {
    return Math.ceil(this.totalCount() / this.pageSize);
  }

  openCategories() {
    this.editingCategorySignal.set(null);
    this.categoryForm.reset({ name: '', isActive: true });
    this.showCategoriesSignal.set(true);
  }

  closeCategories() {
    this.showCategoriesSignal.set(false);
    this.editingCategorySignal.set(null);
    this.categoryForm.reset({ name: '', isActive: true });
  }

  editCategory(category: ProductCategory) {
    this.editingCategorySignal.set(category);
    this.categoryForm.patchValue({ name: category.name, isActive: category.isActive });
  }

  saveCategory() {
    if (this.categoryForm.invalid) return;
    const { name, isActive } = this.categoryForm.value;
    const editing = this.editingCategory();

    if (editing) {
      this.productsService.updateCategory(editing.id, name, isActive).subscribe({
        next: (updated) => {
          this.categoriesSignal.update(list => list.map(c => c.id === updated.id ? updated : c));
          this.editingCategorySignal.set(null);
          this.categoryForm.reset({ name: '', isActive: true });
          this.snackBar.open('Categoría actualizada', 'Ok', { duration: 3000 });
        },
        error: (err) => {
          const msg = err?.error?.error ?? 'Error al actualizar categoría';
          this.snackBar.open(msg, 'Cerrar', { duration: 5000 });
        }
      });
    } else {
      this.productsService.createCategory(name).subscribe({
        next: (created) => {
          this.categoriesSignal.update(list => [...list, created]);
          this.categoryForm.reset({ name: '', isActive: true });
          this.snackBar.open('Categoría creada', 'Ok', { duration: 3000 });
        },
        error: (err) => {
          const msg = err?.error?.error ?? 'Error al crear categoría';
          this.snackBar.open(msg, 'Cerrar', { duration: 5000 });
        }
      });
    }
  }

  deleteCategory(category: ProductCategory) {
    if (!confirm(`¿Eliminar la categoría "${category.name}"?`)) return;
    this.productsService.deleteCategory(category.id).subscribe({
      next: () => {
        this.categoriesSignal.update(list => list.filter(c => c.id !== category.id));
        this.snackBar.open('Categoría eliminada', 'Ok', { duration: 3000 });
      },
      error: (err) => {
        const msg = err?.error?.error ?? 'Error al eliminar categoría';
        this.snackBar.open(msg, 'Cerrar', { duration: 5000 });
      }
    });
  }
}

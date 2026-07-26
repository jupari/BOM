import { Injectable, signal, computed, inject } from '@angular/core';
import { CategoriesService, Category } from './categories.service';

@Injectable({
  providedIn: 'root'
})
export class CategoriesStore {
  private categoriesService = inject(CategoriesService);

  private _categories = signal<Category[]>([]);
  private _loaded = signal(false);
  private _loadError = signal(false);

  readonly categories = this._categories.asReadonly();
  readonly loaded = this._loaded.asReadonly();
  readonly loadError = this._loadError.asReadonly();

  readonly activeCategories = computed(() =>
    this._categories().filter(c => c.isActive)
  );

  load() {
    if (this._loaded()) return;
    this._loadError.set(false);
    this.categoriesService.getCategories().subscribe({
      next: (cats) => {
        this._categories.set(cats);
        this._loaded.set(true);
      },
      error: () => {
        this._loadError.set(true);
      }
    });
  }

  reload() {
    this._loaded.set(false);
    this.load();
  }

  set(categories: Category[]) {
    this._categories.set(categories);
    this._loaded.set(true);
  }

  add(category: Category) {
    this._categories.update(list => [...list, category]);
  }

  update(updated: Category) {
    this._categories.update(list =>
      list.map(c => c.id === updated.id ? updated : c)
    );
  }

  remove(categoryId: string) {
    this._categories.update(list => list.filter(c => c.id !== categoryId));
  }

  getLabel(name: string): string {
    return this._categories().find(c => c.name === name)?.label ?? name;
  }

  getIcon(name: string): string {
    return this._categories().find(c => c.name === name)?.icon ?? 'category';
  }
}

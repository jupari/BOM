import { Injectable, signal, computed, inject } from '@angular/core';
import { CustomerTypesService, CustomerType } from './customer-types.service';

@Injectable({
  providedIn: 'root'
})
export class CustomerTypesStore {
  private customerTypesService = inject(CustomerTypesService);

  private _types = signal<CustomerType[]>([]);
  private _loaded = signal(false);
  private _loadError = signal(false);

  readonly types = this._types.asReadonly();
  readonly loaded = this._loaded.asReadonly();
  readonly loadError = this._loadError.asReadonly();

  readonly activeTypes = computed(() =>
    this._types().filter(t => t.isActive)
  );

  load() {
    if (this._loaded()) return;
    this._loadError.set(false);
    this.customerTypesService.getCustomerTypes().subscribe({
      next: (types) => {
        this._types.set(types);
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

  set(types: CustomerType[]) {
    this._types.set(types);
    this._loaded.set(true);
  }

  add(type: CustomerType) {
    this._types.update(list => [...list, type]);
  }

  update(updated: CustomerType) {
    this._types.update(list =>
      list.map(t => t.id === updated.id ? updated : t)
    );
  }

  getLabel(name: string): string {
    return this._types().find(t => t.name === name)?.label ?? name;
  }
}

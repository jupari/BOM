import { Pipe, PipeTransform, inject } from '@angular/core';
import { CategoriesStore } from '../../features/categories/categories.store';

@Pipe({
  name: 'categoryLabel',
  standalone: true
})
export class CategoryLabelPipe implements PipeTransform {
  private store = inject(CategoriesStore);

  transform(name: string): { label: string; icon: string } {
    const cats = this.store.categories();
    const found = cats.find(c => c.name === name);
    const raw = found ? found.label : name;
    const label = raw.length > 0
      ? raw[0].toUpperCase() + raw.slice(1).toLowerCase()
      : raw;
    return { label, icon: found ? found.icon : 'category' };
  }
}

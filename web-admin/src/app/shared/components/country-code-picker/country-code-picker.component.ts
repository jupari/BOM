import { Component, ElementRef, HostListener, forwardRef, signal, inject, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ControlValueAccessor, NG_VALUE_ACCESSOR, FormsModule } from '@angular/forms';
import { COUNTRY_CALLING_CODES, CountryCallingCode } from '../../data/country-calling-codes';

@Component({
  selector: 'app-country-code-picker',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './country-code-picker.component.html',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => CountryCodePickerComponent),
      multi: true
    }
  ]
})
export class CountryCodePickerComponent implements ControlValueAccessor {
  private elementRef = inject(ElementRef<HTMLElement>);

  readonly countries = COUNTRY_CALLING_CODES;

  open = signal(false);
  search = signal('');
  selected = signal<CountryCallingCode>(COUNTRY_CALLING_CODES[0]);
  disabled = signal(false);

  private onChange: (value: string) => void = () => {};
  private onTouched: () => void = () => {};

  filtered = computed(() => {
    const term = this.search().trim().toLowerCase();
    if (!term) return this.countries;
    return this.countries.filter(c =>
      c.name.toLowerCase().includes(term) || c.dialCode.includes(term)
    );
  });

  writeValue(value: string): void {
    const match = this.countries.find(c => c.dialCode === value);
    this.selected.set(match ?? this.countries[0]);
  }

  registerOnChange(fn: (value: string) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled.set(isDisabled);
  }

  toggle() {
    if (this.disabled()) return;
    const next = !this.open();
    this.open.set(next);
    if (next) {
      this.search.set('');
    } else {
      this.onTouched();
    }
  }

  select(country: CountryCallingCode) {
    this.selected.set(country);
    this.onChange(country.dialCode);
    this.open.set(false);
    this.onTouched();
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    if (!this.elementRef.nativeElement.contains(event.target as Node)) {
      this.open.set(false);
    }
  }

  @HostListener('document:keydown.escape')
  onEscape() {
    this.open.set(false);
  }
}

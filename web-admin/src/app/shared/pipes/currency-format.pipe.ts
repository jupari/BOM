import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'currencyFormat',
  standalone: true
})
export class CurrencyFormatPipe implements PipeTransform {
  transform(value: number | null | undefined, currency: string = 'COP'): string {
    if (!value) return `$0 ${currency}`;

    const currencySymbols: { [key: string]: string } = {
      COP: '$',
      USD: 'US$',
      EUR: '€'
    };

    const symbol = currencySymbols[currency] || currency;

    if (currency === 'COP') {
      return `${symbol} ${new Intl.NumberFormat('es-CO').format(value)}`;
    }

    return `${symbol} ${value.toFixed(2)}`;
  }
}

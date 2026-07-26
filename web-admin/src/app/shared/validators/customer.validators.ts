import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

const NIT_PATTERN = /^(\d{1,3}(?:\.\d{3})*|\d{6,15})-(\d)$/;
const CEDULA_PATTERN = /^\d{6,10}$/;
const CO_LOCAL_PHONE_PATTERN = /^(3\d{9}|60[1-8]\d{7}|\d{7})$/;
const GENERIC_LOCAL_PHONE_PATTERN = /^\d{4,12}$/;
const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[A-Za-z]{2,}$/;
const HAS_LETTER_PATTERN = /[A-Za-zÀ-ÿ]/;

// DIAN módulo-11 check-digit algorithm for Colombian NIT numbers.
const NIT_WEIGHTS = [3, 7, 13, 17, 19, 23, 29, 37, 41, 43, 47, 53, 59, 67, 71];

function computeNitCheckDigit(digitsOnly: string): number {
  let sum = 0;
  for (let i = 0; i < digitsOnly.length && i < NIT_WEIGHTS.length; i++) {
    const digit = Number(digitsOnly[digitsOnly.length - 1 - i]);
    sum += digit * NIT_WEIGHTS[i];
  }
  const remainder = sum % 11;
  return remainder === 0 || remainder === 1 ? remainder : 11 - remainder;
}

export function businessNameValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = (control.value ?? '').toString().trim();
    if (!value) return null;
    if (value.length < 2) return { businessName: 'Debe tener al menos 2 caracteres' };
    if (!HAS_LETTER_PATTERN.test(value)) return { businessName: 'Debe contener al menos una letra' };
    return null;
  };
}

export function documentNumberValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = (control.value ?? '').toString().trim();
    if (!value) return null;

    const nitMatch = value.match(NIT_PATTERN);
    if (nitMatch) {
      const base = nitMatch[1].replace(/\./g, '');
      const checkDigit = Number(nitMatch[2]);
      return computeNitCheckDigit(base) === checkDigit
        ? null
        : { documentNumber: 'El dígito de verificación del NIT no coincide' };
    }

    if (CEDULA_PATTERN.test(value)) return null;

    return { documentNumber: 'Debe ser una cédula (6-10 dígitos) o un NIT válido (ej: 900.123.456-8)' };
  };
}

/** Validates the local subscriber number against the country code selected in the sibling `phoneCountryCode` control. */
export function phoneNumberValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const raw = (control.value ?? '').toString().trim();
    if (!raw) return null;

    const cleaned = raw.replace(/[\s\-().]/g, '');
    if (!/^\d+$/.test(cleaned)) {
      return { phone: 'Solo debe contener números' };
    }

    const countryCode = control.parent?.get('phoneCountryCode')?.value ?? '+57';

    if (countryCode === '+57') {
      return CO_LOCAL_PHONE_PATTERN.test(cleaned)
        ? null
        : { phone: 'Celular: 10 dígitos (ej: 3001234567). Fijo: 10 dígitos con indicativo (ej: 6011234567) o 7 dígitos locales' };
    }

    return GENERIC_LOCAL_PHONE_PATTERN.test(cleaned)
      ? null
      : { phone: 'El número debe tener entre 4 y 12 dígitos' };
  };
}

export function strictEmailValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = (control.value ?? '').toString().trim();
    if (!value) return null;
    return EMAIL_PATTERN.test(value) ? null : { email: 'Formato de email inválido (ej: nombre@dominio.com)' };
  };
}

export function addressValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = (control.value ?? '').toString().trim();
    if (!value) return null;
    if (value.length < 5) return { address: 'La dirección es demasiado corta' };
    if (!HAS_LETTER_PATTERN.test(value)) return { address: 'Debe contener texto descriptivo, no solo números' };
    return null;
  };
}

const STREET_TYPE_MAP: Record<string, string> = {
  cl: 'Calle', cll: 'Calle', calle: 'Calle',
  cr: 'Carrera', cra: 'Carrera', kr: 'Carrera', kra: 'Carrera', carrera: 'Carrera',
  av: 'Avenida', avda: 'Avenida', avenida: 'Avenida',
  dg: 'Diagonal', diag: 'Diagonal', diagonal: 'Diagonal',
  tv: 'Transversal', trans: 'Transversal', transversal: 'Transversal',
  ac: 'Avenida Calle', acr: 'Avenida Carrera',
  mz: 'Manzana', mza: 'Manzana', manzana: 'Manzana',
  cir: 'Circular', circular: 'Circular',
  km: 'Kilómetro', kilometro: 'Kilómetro',
};

const CONNECTORS = new Set(['de', 'del', 'la', 'el', 'los', 'las', 'y']);

/** Normalizes free-typed Colombian addresses to a consistent format (expands abbreviations, unifies "#", title-cases). */
export function formatColombianAddress(raw: string): string {
  let value = raw.trim().replace(/\s+/g, ' ');
  if (!value) return value;

  value = value.replace(/\b(nro|no|n)\.?\s*/gi, '# ');

  const tokens = value.split(' ');
  const formatted = tokens.map((token, index) => {
    const cleaned = token.replace(/[.,]+$/, '');
    const trailingPunct = token.slice(cleaned.length);
    const lower = cleaned.toLowerCase();

    const previousEndsComma = index > 0 && /,\s*$/.test(tokens[index - 1] ?? '');
    if (STREET_TYPE_MAP[lower] && (index === 0 || previousEndsComma)) {
      return STREET_TYPE_MAP[lower] + trailingPunct;
    }

    if (CONNECTORS.has(lower) && index > 0) {
      return lower + trailingPunct;
    }

    if (/^\d/.test(cleaned) || cleaned === '#') {
      return token;
    }

    const capitalized = cleaned.charAt(0).toUpperCase() + cleaned.slice(1).toLowerCase();
    return capitalized + trailingPunct;
  });

  return formatted.join(' ');
}

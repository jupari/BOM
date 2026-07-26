import { COUNTRY_CALLING_CODES } from '../data/country-calling-codes';

const DEFAULT_CODE = '+57';

export function splitPhone(phone: string | null | undefined): { code: string; number: string } {
  const raw = (phone ?? '').trim();
  if (!raw) return { code: DEFAULT_CODE, number: '' };

  if (raw.startsWith('+')) {
    // Longest-prefix match first so "+1" doesn't shadow "+1809"-style entries, etc.
    const byLength = [...COUNTRY_CALLING_CODES].sort((a, b) => b.dialCode.length - a.dialCode.length);
    const match = byLength.find(c => raw.startsWith(c.dialCode));
    if (match) return { code: match.dialCode, number: raw.slice(match.dialCode.length) };
  }

  return { code: DEFAULT_CODE, number: raw };
}

export function combinePhone(code: string, number: string): string {
  const digits = number.trim();
  return digits ? `${code}${digits}` : '';
}

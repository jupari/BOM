/**
 * Describes one column of a filterable/paginated admin table — the shape every
 * table following the per-column-filter pattern (see customers.page.ts, the
 * reference implementation) builds its `columns` signal from.
 *
 * Previously declared inside customers.page.ts (a feature file) and re-declared
 * verbatim in field-agents.page.ts. Import this instead of redeclaring it.
 */
export interface ColumnDef {
  key: string;
  label: string;
  filterParam?: string;
  filterType?: 'text' | 'select';
  align?: 'left' | 'center';
  selectOptions?: { value: string; label: string }[];
}

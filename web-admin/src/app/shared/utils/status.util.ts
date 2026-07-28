/**
 * The backend is inconsistent about report/expense status casing: `/expenses/reports`
 * returns PascalCase (`Draft`, `Submitted`, `Approved`, `Rejected` — from C#'s
 * `ExpenseReportStatus.ToString()`), while `/expenses` and `/approvals` return
 * UPPERCASE. `StatusBadgeComponent`/`StatusBadgePipe` only ever matched UPPERCASE
 * keys, so PascalCase values silently fell through to the DRAFT/neutral default —
 * which is why manage-reports.page.ts ended up with its own duplicate
 * getStatusColor()/getStatusIcon(). Fixing this here (not in the backend response
 * shape) avoids touching an API the mobile app also consumes.
 */
export function normalizeReportStatus(status: string | null | undefined): string {
  return (status ?? '').trim().toUpperCase();
}

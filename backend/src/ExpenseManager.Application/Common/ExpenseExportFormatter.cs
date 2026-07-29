using System.Text;
using ExpenseManager.Application.DTOs.Expenses;

namespace ExpenseManager.Application.Common;

/// <summary>Pure CSV formatting for expense-level exports — no I/O, easy to unit test.</summary>
public static class ExpenseExportFormatter
{
    private static readonly string[] Headers =
    {
        "Fecha", "Empleado", "Categoria", "Monto", "Moneda", "Estado", "ViolacionPolitica", "Descripcion"
    };

    public static byte[] ToCsv(IReadOnlyList<ExpenseListItemResponse> items)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", Headers));

        foreach (var item in items)
        {
            var fields = new[]
            {
                item.Date.ToString("yyyy-MM-dd"),
                item.EmployeeName,
                item.Category,
                item.Amount.ToString(System.Globalization.CultureInfo.InvariantCulture),
                item.Currency,
                item.ReportStatus,
                item.PolicyViolation ? (item.ViolationMessage ?? "Si") : string.Empty,
                item.Description
            };

            sb.AppendLine(string.Join(",", fields.Select(Escape)));
        }

        // UTF-8 BOM so Excel on Windows (the primary consumer here) doesn't mangle accents.
        return new byte[] { 0xEF, 0xBB, 0xBF }.Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }

    private static string Escape(string? value)
    {
        value ??= string.Empty;
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
        return value;
    }
}

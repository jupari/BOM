using System.Text.RegularExpressions;

namespace ExpenseManager.Application.Common;

/// <summary>
/// Validates name/phone/email fields shared by any person-like record (Customer contacts, User/FieldAgent profiles).
/// </summary>
public static class PersonFieldValidator
{
    private static readonly Regex CoPhonePattern = new(@"^(3\d{9}|60[1-8]\d{7}|\d{7})$", RegexOptions.Compiled);
    private static readonly Regex IntlPhonePattern = new(@"^\+\d{8,15}$", RegexOptions.Compiled);
    private static readonly Regex EmailPattern = new(@"^[^\s@]+@[^\s@]+\.[A-Za-z]{2,}$", RegexOptions.Compiled);
    private static readonly Regex HasLetterPattern = new(@"[A-Za-zÀ-ÿ]", RegexOptions.Compiled);

    public static void ValidateName(string name, string fieldLabel = "El nombre")
    {
        var trimmed = (name ?? string.Empty).Trim();

        if (trimmed.Length < 2)
            throw new InvalidOperationException($"{fieldLabel} debe tener al menos 2 caracteres");

        if (trimmed.Length > 256)
            throw new InvalidOperationException($"{fieldLabel} no puede exceder 256 caracteres");

        if (!HasLetterPattern.IsMatch(trimmed))
            throw new InvalidOperationException($"{fieldLabel} debe contener al menos una letra");
    }

    public static void ValidatePhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return;

        var cleaned = Regex.Replace(phone.Trim(), @"[\s\-().]", "");
        var withoutPlus = cleaned.StartsWith('+') ? cleaned[1..] : cleaned;

        // Try the strict Colombian mobile/landline/local shapes first, then fall back to a
        // generic "+<country code><digits>" check for numbers from other countries.
        if (CoPhonePattern.IsMatch(withoutPlus)) return;
        if (cleaned.StartsWith('+') && IntlPhonePattern.IsMatch(cleaned)) return;

        throw new InvalidOperationException("El teléfono no es válido. Use un celular (10 dígitos), fijo con indicativo (ej: 6011234567) o formato internacional (ej: +14155552671)");
    }

    public static void ValidateEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) return;

        if (!EmailPattern.IsMatch(email.Trim()))
            throw new InvalidOperationException("El email no tiene un formato válido");
    }
}

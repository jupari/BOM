using System.Text.RegularExpressions;
using ExpenseManager.Application.Common;

namespace ExpenseManager.Application.Features.Customers;

public static class CustomerFieldValidator
{
    private static readonly int[] NitWeights = { 3, 7, 13, 17, 19, 23, 29, 37, 41, 43, 47, 53, 59, 67, 71 };
    private static readonly Regex NitPattern = new(@"^(\d{1,3}(?:\.\d{3})*|\d{6,15})-(\d)$", RegexOptions.Compiled);
    private static readonly Regex CedulaPattern = new(@"^\d{6,10}$", RegexOptions.Compiled);
    private static readonly Regex HasLetterPattern = new(@"[A-Za-zÀ-ÿ]", RegexOptions.Compiled);

    public static void ValidateName(string name) =>
        PersonFieldValidator.ValidateName(name, "El nombre o razón social");

    public static void ValidateDocumentNumber(string? documentNumber)
    {
        if (string.IsNullOrWhiteSpace(documentNumber)) return;

        var trimmed = documentNumber.Trim();

        var nitMatch = NitPattern.Match(trimmed);
        if (nitMatch.Success)
        {
            var baseNumber = nitMatch.Groups[1].Value.Replace(".", "");
            var checkDigit = int.Parse(nitMatch.Groups[2].Value);
            if (ComputeNitCheckDigit(baseNumber) != checkDigit)
                throw new InvalidOperationException("El NIT no es válido: el dígito de verificación no coincide");
            return;
        }

        if (CedulaPattern.IsMatch(trimmed)) return;

        throw new InvalidOperationException("El documento debe ser una cédula (6-10 dígitos) o un NIT válido (ej: 900.123.456-8)");
    }

    public static void ValidatePhone(string? phone) => PersonFieldValidator.ValidatePhone(phone);

    public static void ValidateEmail(string? email) => PersonFieldValidator.ValidateEmail(email);

    public static void ValidateAddress(string? address)
    {
        if (string.IsNullOrWhiteSpace(address)) return;

        var trimmed = address.Trim();

        if (trimmed.Length < 5)
            throw new InvalidOperationException("La dirección es demasiado corta");

        if (trimmed.Length > 500)
            throw new InvalidOperationException("La dirección no puede exceder 500 caracteres");

        if (!HasLetterPattern.IsMatch(trimmed))
            throw new InvalidOperationException("La dirección debe contener texto descriptivo, no solo números");
    }

    private static int ComputeNitCheckDigit(string digitsOnly)
    {
        var sum = 0;
        for (var i = 0; i < digitsOnly.Length && i < NitWeights.Length; i++)
        {
            var digit = digitsOnly[digitsOnly.Length - 1 - i] - '0';
            sum += digit * NitWeights[i];
        }

        var remainder = sum % 11;
        return remainder is 0 or 1 ? remainder : 11 - remainder;
    }
}

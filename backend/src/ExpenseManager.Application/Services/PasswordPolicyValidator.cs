using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Services;

public static class PasswordPolicyValidator
{
    public static List<string> Validate(string password, SecurityPolicy policy)
    {
        var errors = new List<string>();

        if (string.IsNullOrEmpty(password) || password.Length < policy.PasswordMinLength)
        {
            errors.Add($"La contraseña debe tener al menos {policy.PasswordMinLength} caracteres");
        }

        if (policy.RequireUppercase && !password.Any(char.IsUpper))
        {
            errors.Add("Debe incluir al menos una letra mayúscula");
        }

        if (policy.RequireLowercase && !password.Any(char.IsLower))
        {
            errors.Add("Debe incluir al menos una letra minúscula");
        }

        if (policy.RequireDigit && !password.Any(char.IsDigit))
        {
            errors.Add("Debe incluir al menos un número");
        }

        if (policy.RequireSpecialChar && password.All(char.IsLetterOrDigit))
        {
            errors.Add("Debe incluir al menos un carácter especial");
        }

        return errors;
    }
}

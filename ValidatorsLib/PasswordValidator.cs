using System.Text.RegularExpressions;
using ValidatorsLib.Models;

namespace ValidatorsLib
{
    public static class PasswordValidator
    {
        public static ValidationResult Validate(string password, int minLength = 8, int maxLength = 20, string specialChars = "#$%^&_")
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(password))
            {
                result.AddError("Password cannot be empty");
                return result;
            }
            if (minLength > 0 && password.Length < minLength)
                result.AddError($"Minimum {minLength} characters required");

            if (maxLength > 0 && password.Length > maxLength)
                result.AddError($"Maximum {maxLength} characters allowed");

            if (!Regex.IsMatch(password, @"\d"))
                result.AddError("At least one digit is required");

            if (!Regex.IsMatch(password, $"[{Regex.Escape(specialChars)}]"))
                result.AddError($"Special character required: {specialChars}");

            if (!Regex.IsMatch(password, "[A-Z]"))
                result.AddError("Uppercase letter required");

            if (!Regex.IsMatch(password, "[a-z]"))
                result.AddError("Lowercase letter required");

            return result;
        }
    }
}

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using ValidatorsLib.Models;

namespace ValidatorsLib
{
    public static class AgeValidator
    {
        public static ValidationResult Validate(string ageInput, bool required = true)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(ageInput))
            {
                if (required)
                    result.AddError("Age field is required");
                return result;
            }

            ageInput = ageInput.Trim();
            if (ageInput.IndexOfAny(new[] { 'e', 'E', 'x', 'X' }) >= 0)
            {
                result.AddError("Please enter a valid number");
                return result;
            }
            Match match = Regex.Match(ageInput, @"([+-]?\d+[.,]?\d*)");
            if (!match.Success)
            {
                result.AddError("Please enter a valid number");
                return result;
            }
            string numericPart = ExtractNumericPart(ageInput);

            if (string.IsNullOrEmpty(numericPart))
            {
                result.AddError("Please enter a valid number");
                return result;
            }
            if (!decimal.TryParse(numericPart,
                      NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                      CultureInfo.InvariantCulture,
                      out decimal age))
            {
                result.AddError("Please enter a valid number");
                return result;
            }
            if (age > 150 || age < 0)
            {
                result.AddError("Invalid age value");
                return result;
            }
            if (age < 18m)
            {
                result.AddError("Age must be 18 or older");
            }

            return result;
        }
        private static string ExtractNumericPart(string input)
        {
            StringBuilder sb = new StringBuilder();
            bool hasDigit = false;
            bool hasDecimal = false;
            bool hasSign = false;

            foreach (char c in input)
            {
                if (char.IsDigit(c))
                {
                    sb.Append(c);
                    hasDigit = true;
                }
                else if (c == '.' || c == ',')
                {
                    if (!hasDecimal && hasDigit)
                    {
                        sb.Append('.');
                        hasDecimal = true;
                    }
                    else
                    {
                        break;
                    }
                }
                else if (c == '+' || c == '-')
                {
                    if (!hasSign && !hasDigit)
                    {
                        sb.Append(c);
                        hasSign = true;
                    }
                    else
                    {
                        break;
                    }
                }
                else if (hasDigit)
                {
                    break;
                }
                else
                {
                    continue;
                }
            }

            return sb.ToString();
        }
    }
}
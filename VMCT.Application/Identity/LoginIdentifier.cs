using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace VMCT.Application.Identity;

public static partial class LoginIdentifier
{
    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var identifier = value.Trim();
        if (identifier.Contains('@'))
            return new EmailAddressAttribute().IsValid(identifier);

        if (!PhoneCharactersRegex().IsMatch(identifier))
            return false;

        var digits = identifier.Count(char.IsAsciiDigit);
        return digits is >= 7 and <= 15 && identifier.Count(character => character == '+') <= 1 &&
            (!identifier.Contains('+') || identifier.StartsWith('+'));
    }

    public static string Normalize(string value)
    {
        var identifier = value.Trim();
        if (identifier.Contains('@'))
            return identifier.ToUpperInvariant();

        var prefix = identifier.StartsWith('+') ? "+" : string.Empty;
        return prefix + new string(identifier.Where(char.IsAsciiDigit).ToArray());
    }

    [GeneratedRegex(@"^[+0-9\s().-]+$")]
    private static partial Regex PhoneCharactersRegex();
}

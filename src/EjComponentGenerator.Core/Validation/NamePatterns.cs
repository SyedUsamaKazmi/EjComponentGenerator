using System.Text.RegularExpressions;

namespace EjComponentGenerator.Core.Validation;

/// <summary>The naming shapes that existing components use. One place so rules and tests agree.</summary>
public static partial class NamePatterns
{
    /// <summary>Upper-case letters and digits starting with a letter: NCCONF, ILAWD, CAFEECALC.</summary>
    public static bool IsComponentCode(string value) => ComponentCodeRegex().IsMatch(value);

    /// <summary>Letters and digits starting with a letter, no spaces: CAFeeCalculation, JailCredit.</summary>
    public static bool IsIdentifier(string value) => IdentifierRegex().IsMatch(value);

    /// <summary>Like an identifier but underscores are allowed: IL_MonetaryAward, CAFeeCalculation.</summary>
    public static bool IsFileStem(string value) => FileStemRegex().IsMatch(value);

    [GeneratedRegex("^[A-Za-z][A-Za-z0-9_]*$")]
    private static partial Regex FileStemRegex();

    [GeneratedRegex("^[A-Z][A-Z0-9]*$")]
    private static partial Regex ComponentCodeRegex();

    [GeneratedRegex("^[A-Za-z][A-Za-z0-9]*$")]
    private static partial Regex IdentifierRegex();
}

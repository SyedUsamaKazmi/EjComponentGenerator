using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Validation.Rules;

/// <summary>Enabled tokens need a unique word, a GUID, and fields that exist on the component.</summary>
public sealed class TokensRule : ISpecRule
{
    public IEnumerable<ValidationIssue> Check(ComponentSpec spec)
    {
        var enabled = spec.Tokens.Where(token => token.Enabled).ToList();
        var fieldNames = spec.Fields.Select(field => field.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var duplicate in enabled.GroupBy(t => t.Word, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1))
        {
            yield return ValidationIssue.Error($"Tokens[{duplicate.Key}]", "The token word is used more than once.");
        }

        foreach (var token in enabled)
        {
            foreach (var issue in CheckToken(token, fieldNames))
            {
                yield return issue;
            }
        }
    }

    private static IEnumerable<ValidationIssue> CheckToken(TokenSpec token, HashSet<string> fieldNames)
    {
        var location = $"Tokens[{token.Word}]";

        if (!NamePatterns.IsIdentifier(token.Word))
        {
            yield return ValidationIssue.Error(location, "The token word must be letters and digits only, with no spaces.");
        }

        if (!Guid.TryParse(token.TokenGuid, out _))
        {
            yield return ValidationIssue.Error(location, "The token GUID is missing or not a valid GUID.");
        }

        if (token.FieldNames.Count == 0)
        {
            yield return ValidationIssue.Error(location, "The token must read at least one field.");
        }

        foreach (var name in token.FieldNames.Where(name => !fieldNames.Contains(name)))
        {
            yield return ValidationIssue.Error(location, $"The token reads the field '{name}', which is not on the component.");
        }
    }
}

using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Validation.Rules;

/// <summary>
/// A code table this package creates needs every ID typed in by the user (the tool never invents
/// them), and a name with no stray whitespace.
/// </summary>
public sealed class CodeTablesRule : ISpecRule
{
    public IEnumerable<ValidationIssue> Check(ComponentSpec spec)
    {
        foreach (var duplicate in spec.CodeTables.GroupBy(t => $"{t.Namespace}.{t.Name}", StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1))
        {
            yield return ValidationIssue.Error($"CodeTables[{duplicate.Key}]", "The code table is defined more than once.");
        }

        foreach (var table in spec.CodeTables)
        {
            foreach (var issue in CheckTable(table))
            {
                yield return issue;
            }
        }
    }

    private static IEnumerable<ValidationIssue> CheckTable(CodeTableSpec table)
    {
        var location = $"CodeTables[{table.Name}]";

        if (!NamePatterns.IsIdentifier(table.Name))
        {
            yield return ValidationIssue.Error(location, "The table name must be letters and digits only, with no spaces (one existing package has a trailing space).");
        }

        if (!table.Create)
        {
            yield break;
        }

        foreach (var (name, value) in RequiredIds(table))
        {
            if (value is null or <= 0)
            {
                yield return ValidationIssue.Error(location, $"{name} is required for a new code table.");
            }
        }

        if (!Guid.TryParse(table.MenuGroupGuid, out _))
        {
            yield return ValidationIssue.Error(location, "The menu group GUID is missing or not a valid GUID.");
        }

        if (!Guid.TryParse(table.MenuItemGuid, out _))
        {
            yield return ValidationIssue.Error(location, "The menu item GUID is missing or not a valid GUID.");
        }

        if (string.IsNullOrWhiteSpace(table.DisplayName))
        {
            yield return ValidationIssue.Error(location, "The display name is required for a new code table.");
        }
    }

    private static IEnumerable<(string Name, int? Value)> RequiredIds(CodeTableSpec table)
    {
        yield return ("The cache table ID", table.CacheTableId);
        yield return ("The right ID", table.RightId);
        yield return ("The right group ID", table.RightGroupId);
        yield return ("The right type ID", table.RightTypeId);
    }
}

using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Validation.Rules;

/// <summary>A collection needs real table/schema names, fields, both provider IDs, and a registration GUID.</summary>
public sealed class CollectionsRule : ISpecRule
{
    public IEnumerable<ValidationIssue> Check(ComponentSpec spec)
    {
        foreach (var duplicate in spec.Collections.GroupBy(c => c.ItemName, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1))
        {
            yield return ValidationIssue.Error($"Collections[{duplicate.Key}]", "The collection item name is used more than once.");
        }

        foreach (var collection in spec.Collections)
        {
            foreach (var issue in CheckCollection(collection))
            {
                yield return issue;
            }
        }
    }

    private static IEnumerable<ValidationIssue> CheckCollection(CollectionSpec collection)
    {
        var location = $"Collections[{collection.ItemName}]";

        foreach (var (label, value) in new[] { ("item name", collection.ItemName), ("table name", collection.TableName), ("schema", collection.Schema) })
        {
            if (!NamePatterns.IsIdentifier(value))
            {
                yield return ValidationIssue.Error(location, $"The {label} must be letters and digits only, with no spaces.");
            }
        }

        if (collection.SaveProviderId is null or <= 0)
        {
            yield return ValidationIssue.Error(location, "The save provider ID is required.");
        }

        if (collection.LoadProviderId is null or <= 0)
        {
            yield return ValidationIssue.Error(location, "The load provider ID is required.");
        }

        if (collection.Fields.Count == 0)
        {
            yield return ValidationIssue.Error(location, "A collection needs at least one field.");
        }

        foreach (var duplicate in collection.Fields.GroupBy(f => f.Name, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1))
        {
            yield return ValidationIssue.Error(location, $"The collection field '{duplicate.Key}' is used more than once.");
        }

        foreach (var field in collection.Fields.Where(f => !NamePatterns.IsIdentifier(f.Name)))
        {
            yield return ValidationIssue.Error(location, $"The collection field name '{field.Name}' must be letters and digits only.");
        }

        foreach (var field in collection.Fields.Where(f => f.SqlType == SqlType.VarChar && f.Length is null or <= 0))
        {
            yield return ValidationIssue.Error(location, $"The text field '{field.Name}' needs a length.");
        }

        if (collection.RegisterAgainstComponentGuids.Count == 0
            || collection.RegisterAgainstComponentGuids.Any(guid => !Guid.TryParse(guid, out _)))
        {
            yield return ValidationIssue.Error(location, "Register the collection against at least one valid component GUID.");
        }
    }
}

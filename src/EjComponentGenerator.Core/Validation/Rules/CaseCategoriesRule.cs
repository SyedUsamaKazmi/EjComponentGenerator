using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Validation.Rules;

/// <summary>Every case category needs its own, well-formed, unique component GUID.</summary>
public sealed class CaseCategoriesRule : ISpecRule
{
    public IEnumerable<ValidationIssue> Check(ComponentSpec spec)
    {
        if (spec.CaseCategories.Count == 0)
        {
            yield return ValidationIssue.Error("CaseCategories", "At least one case category is required.");
        }

        foreach (var duplicate in spec.CaseCategories.GroupBy(c => c.Key, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1))
        {
            yield return ValidationIssue.Error($"CaseCategories[{duplicate.Key}]", "The case category is listed more than once.");
        }

        foreach (var duplicate in spec.CaseCategories
                     .Where(c => Guid.TryParse(c.ComponentGuid, out _))
                     .GroupBy(c => Guid.Parse(c.ComponentGuid))
                     .Where(g => g.Count() > 1))
        {
            yield return ValidationIssue.Error("CaseCategories", $"The component GUID {duplicate.Key} is used for more than one category.");
        }

        foreach (var category in spec.CaseCategories)
        {
            var location = $"CaseCategories[{category.Key}]";

            if (string.IsNullOrWhiteSpace(category.Key))
            {
                yield return ValidationIssue.Error(location, "The case category key is required (CR, CV, FAM, ...).");
            }

            if (!Guid.TryParse(category.ComponentGuid, out _))
            {
                yield return ValidationIssue.Error(location, "The component GUID is missing or not a valid GUID.");
            }
        }
    }
}

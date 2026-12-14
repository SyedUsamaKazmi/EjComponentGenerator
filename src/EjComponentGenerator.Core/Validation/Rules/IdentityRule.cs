using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Validation.Rules;

/// <summary>The component code, names and state must be present and shaped like the existing components.</summary>
public sealed class IdentityRule : ISpecRule
{
    /// <summary>sDispComp stores the code in 10 characters.</summary>
    public const int MaxCodeLength = 10;

    public IEnumerable<ValidationIssue> Check(ComponentSpec spec)
    {
        var identity = spec.Identity;

        if (string.IsNullOrWhiteSpace(identity.Code))
        {
            yield return ValidationIssue.Error("Identity.Code", "The component code is required.");
        }
        else
        {
            if (identity.Code.Length > MaxCodeLength)
            {
                yield return ValidationIssue.Error(
                    "Identity.Code", $"The component code is {identity.Code.Length} characters; the maximum is {MaxCodeLength}.");
            }

            if (!NamePatterns.IsComponentCode(identity.Code))
            {
                yield return ValidationIssue.Error(
                    "Identity.Code", "The component code must be upper-case letters and digits, starting with a letter.");
            }
        }

        foreach (var issue in RequireName("Identity.FileStem", identity.FileStem, "file name stem", NamePatterns.IsFileStem, "letters, digits and underscores"))
        {
            yield return issue;
        }

        foreach (var issue in RequireName("Identity.FolderName", identity.FolderName, "folder name", NamePatterns.IsIdentifier, "letters and digits"))
        {
            yield return issue;
        }

        if (string.IsNullOrWhiteSpace(identity.DisplayName))
        {
            yield return ValidationIssue.Error("Identity.DisplayName", "The display name is required.");
        }

        if (string.IsNullOrWhiteSpace(identity.StateCode))
        {
            yield return ValidationIssue.Error("Identity.StateCode", "The state code is required (it is part of every install path).");
        }
    }

    private static IEnumerable<ValidationIssue> RequireName(
        string location, string value, string description, Func<string, bool> isValid, string allowed)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            yield return ValidationIssue.Error(location, $"The {description} is required.");
        }
        else if (!isValid(value))
        {
            yield return ValidationIssue.Error(location, $"The {description} must be {allowed} only, with no spaces.");
        }
    }
}

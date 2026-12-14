using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Validation.Rules;

/// <summary>Field names must be unique, well-formed, and carry the options their control needs.</summary>
public sealed class FieldsRule : ISpecRule
{
    public IEnumerable<ValidationIssue> Check(ComponentSpec spec)
    {
        foreach (var duplicate in spec.Fields.GroupBy(field => field.Name, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1))
        {
            yield return ValidationIssue.Error($"Fields[{duplicate.Key}]", "The field name is used more than once.");
        }

        foreach (var field in spec.Fields)
        {
            foreach (var issue in CheckField(field))
            {
                yield return issue;
            }
        }
    }

    private static IEnumerable<ValidationIssue> CheckField(FieldSpec field)
    {
        var location = $"Fields[{field.Name}]";

        if (!NamePatterns.IsIdentifier(field.Name))
        {
            yield return ValidationIssue.Error(location, "The field name must be letters and digits only, starting with a letter.");
        }

        if (field.Control == ControlType.MaskedEdit && field.Mask is null)
        {
            yield return ValidationIssue.Error(location, "A masked edit needs a mask kind.");
        }

        if (field.Control is ControlType.Combo or ControlType.MultiPicker)
        {
            foreach (var issue in CheckChoice(location, field.Choice))
            {
                yield return issue;
            }
        }

        if (field.Control == ControlType.RadioButton && string.IsNullOrWhiteSpace(field.Radio?.Group))
        {
            yield return ValidationIssue.Error(location, "A radio button needs a group name.");
        }

        if (field.Control == ControlType.Duration && field.Duration is null)
        {
            yield return ValidationIssue.Error(location, "A duration group needs its duration options.");
        }
    }

    private static IEnumerable<ValidationIssue> CheckChoice(string location, ChoiceOptions? choice)
    {
        if (choice is null)
        {
            yield return ValidationIssue.Error(location, "A combo or multipicker needs to say where its values come from.");
            yield break;
        }

        if (choice.Source == OptionSource.Fixed)
        {
            if (choice.FixedOptions.Count == 0)
            {
                yield return ValidationIssue.Error(location, "A fixed-option list needs at least one option.");
            }

            foreach (var duplicate in choice.FixedOptions.GroupBy(option => option.Value).Where(g => g.Count() > 1))
            {
                yield return ValidationIssue.Error(location, $"The option value '{duplicate.Key}' is used more than once.");
            }
        }
        else if (!choice.CacheTable.Contains('.') || choice.CacheTable.Any(char.IsWhiteSpace))
        {
            yield return ValidationIssue.Error(location, "The code table must be written as Namespace.Table with no spaces.");
        }
    }
}

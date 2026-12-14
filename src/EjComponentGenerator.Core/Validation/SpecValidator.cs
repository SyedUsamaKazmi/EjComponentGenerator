using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Validation;

/// <summary>Runs every rule it is given and collects the issues. New checks are added as new rules.</summary>
public sealed class SpecValidator(IEnumerable<ISpecRule> rules)
{
    private readonly IReadOnlyList<ISpecRule> _rules = rules.ToList();

    public ValidationResult Validate(ComponentSpec spec)
    {
        ArgumentNullException.ThrowIfNull(spec);

        var issues = _rules.SelectMany(rule => rule.Check(spec)).ToList();
        return new ValidationResult(issues);
    }
}

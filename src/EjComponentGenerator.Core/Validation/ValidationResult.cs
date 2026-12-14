namespace EjComponentGenerator.Core.Validation;

public sealed class ValidationResult(IReadOnlyList<ValidationIssue> issues)
{
    public IReadOnlyList<ValidationIssue> Issues { get; } = issues;

    public IEnumerable<ValidationIssue> Errors => Issues.Where(issue => issue.Severity == Severity.Error);

    public IEnumerable<ValidationIssue> Warnings => Issues.Where(issue => issue.Severity == Severity.Warning);

    public bool IsValid => !Errors.Any();
}

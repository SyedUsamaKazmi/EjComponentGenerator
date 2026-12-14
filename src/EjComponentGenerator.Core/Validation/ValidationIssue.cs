namespace EjComponentGenerator.Core.Validation;

public enum Severity
{
    /// <summary>The spec cannot be generated until this is fixed.</summary>
    Error,
    /// <summary>The spec can be generated but the result is probably not what the user wants.</summary>
    Warning,
}

/// <param name="Location">Where in the spec the problem is, e.g. "Fields[CurrentStatus]".</param>
public sealed record ValidationIssue(Severity Severity, string Location, string Message)
{
    public static ValidationIssue Error(string location, string message) => new(Severity.Error, location, message);

    public static ValidationIssue Warning(string location, string message) => new(Severity.Warning, location, message);

    public override string ToString() => $"{Severity}: {Location}: {Message}";
}

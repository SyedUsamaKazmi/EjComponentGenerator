using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Validation;

/// <summary>One independent check of a spec. Rules never change the spec and never depend on each other.</summary>
public interface ISpecRule
{
    IEnumerable<ValidationIssue> Check(ComponentSpec spec);
}

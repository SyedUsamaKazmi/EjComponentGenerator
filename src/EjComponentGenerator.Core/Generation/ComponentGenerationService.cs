using EjComponentGenerator.Core.Spec;
using EjComponentGenerator.Core.Validation;

namespace EjComponentGenerator.Core.Generation;

/// <summary>What a generation run produced. Files are only returned when the spec is valid.</summary>
public sealed record GenerationResult(ValidationResult Validation, IReadOnlyList<GeneratedFile> Files)
{
    public bool Succeeded => Validation.IsValid;
}

/// <summary>
/// Turns a spec into files in memory: validates it, then runs every generator whose output the user
/// asked for and which has something to say. It never touches the disk (see <see cref="FileWriter"/>).
/// </summary>
public sealed class ComponentGenerationService(SpecValidator validator, IEnumerable<IFileGenerator> generators)
{
    private readonly IReadOnlyList<IFileGenerator> _generators = generators.ToList();

    public GenerationResult Generate(ComponentSpec spec)
    {
        ArgumentNullException.ThrowIfNull(spec);

        var validation = validator.Validate(spec);
        if (!validation.IsValid)
        {
            return new GenerationResult(validation, []);
        }

        var files = _generators
            .Where(generator => WasRequested(spec, generator) && generator.Applies(spec))
            .SelectMany(generator => generator.Generate(spec))
            .ToList();

        return new GenerationResult(validation, files);
    }

    private static bool WasRequested(ComponentSpec spec, IFileGenerator generator) =>
        spec.Output.Files.Contains(generator.Kind);
}

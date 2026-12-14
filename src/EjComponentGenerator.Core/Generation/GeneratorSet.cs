using EjComponentGenerator.Core.Generation.Generators;
using EjComponentGenerator.Core.Validation;
using EjComponentGenerator.Core.Validation.Rules;

namespace EjComponentGenerator.Core.Generation;

/// <summary>
/// The one place that lists every generator and every validation rule. Adding an output file or a
/// package type means adding its class here; nothing else needs to change.
/// </summary>
public static class GeneratorSet
{
    public static IReadOnlyList<IFileGenerator> Generators(ITemplateRenderer renderer) =>
    [
        new AppPackageGenerator(renderer),
        DbPackageGenerator.Create(renderer),
        new PublicAccessPackageGenerator(renderer),
        new VersionGateGenerator(renderer),
        new RoleWarningPreGenerator(renderer),
        new PublishBatGenerator(renderer),
        new CodeTableXmlGenerator(renderer),
        new CdsSystemGenerator(renderer),
        new ScreenXmlGenerator(renderer),
        new ScreenScriptGenerator(renderer),
    ];

    public static SpecValidator Validator() => new(
    [
        new IdentityRule(),
        new FieldsRule(),
        new CaseCategoriesRule(),
        new OutputRule(),
        new CodeTablesRule(),
        new TokensRule(),
        new CollectionsRule(),
    ]);

    public static ComponentGenerationService Service() =>
        new(Validator(), Generators(new TemplateRenderer()));
}

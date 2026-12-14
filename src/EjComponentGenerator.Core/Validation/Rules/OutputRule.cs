using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Validation.Rules;

/// <summary>A destination is needed, at least one file is chosen, and chosen files have what they need.</summary>
public sealed class OutputRule : ISpecRule
{
    public IEnumerable<ValidationIssue> Check(ComponentSpec spec)
    {
        if (string.IsNullOrWhiteSpace(spec.Output.DestinationPath))
        {
            yield return ValidationIssue.Error("Output.DestinationPath", "The destination folder is required.");
        }
        else if (spec.Output.DestinationPath.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
        {
            yield return ValidationIssue.Error("Output.DestinationPath", "The destination folder contains characters that are not allowed in a path.");
        }

        if (spec.Output.Files.Count == 0)
        {
            yield return ValidationIssue.Error("Output.Files", "Choose at least one file to generate.");
        }

        if (spec.Output.Files.Contains(OutputFile.PublishBat) && string.IsNullOrWhiteSpace(spec.Packaging.EjNumber))
        {
            yield return ValidationIssue.Error("Packaging.EjNumber", "publish.bat needs the EJ project number.");
        }

        if (spec.Output.Files.Contains(OutputFile.TokenScriptVbs) && !spec.Tokens.Any(t => t.Enabled))
        {
            yield return ValidationIssue.Warning("Tokens", "A token script was chosen but no token is enabled.");
        }

        if (spec.Output.Files.Contains(OutputFile.CodeTableXml) && !spec.CodeTables.Any(t => t.Create))
        {
            yield return ValidationIssue.Warning("CodeTables", "Code table files were chosen but no new code table is defined.");
        }

        if (spec.Output.Files.Overlaps(CollectionFiles) && spec.Collections.Count == 0)
        {
            yield return ValidationIssue.Warning("Collections", "Collection files were chosen but no collection is defined.");
        }
    }

    private static readonly OutputFile[] CollectionFiles =
    [
        OutputFile.CollectionClassVbs,
        OutputFile.CollectionModalHtml,
        OutputFile.CollectionXsl,
        OutputFile.CollectionSql,
        OutputFile.CollectionProviders,
        OutputFile.CollectionRegistration,
    ];
}

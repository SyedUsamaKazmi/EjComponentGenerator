using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators.Db;

/// <summary>The atlas:script block that registers the component's token script. Skipped when there are no tokens.</summary>
public sealed class TokenScriptSection(ITemplateRenderer renderer) : IDbPackageSection
{
    public string? Render(ComponentSpec spec)
    {
        if (!spec.Tokens.Any(token => token.Enabled))
        {
            return null;
        }

        var script = spec.TokenScript;
        return renderer.Render("db-script.imssql.sbn", new
        {
            Guid = script.Guid,
            ShortDesc = XmlText.Attribute(script.ShortDescription),
            Desc = XmlText.Attribute(script.Description),
            AssetName = script.AssetName ?? DefaultAssetName(spec.Identity),
        });
    }

    internal static string DefaultAssetName(ComponentIdentity identity)
    {
        var stem = string.IsNullOrWhiteSpace(identity.PackageBaseName) ? identity.FileStem : identity.PackageBaseName;
        return $"Tyler.Odyssey.{stem}FormTokens.Script";
    }
}

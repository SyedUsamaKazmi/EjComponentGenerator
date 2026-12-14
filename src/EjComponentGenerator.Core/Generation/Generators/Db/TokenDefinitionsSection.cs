using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators.Db;

/// <summary>One atlas:token per enabled token. Skipped when no token is enabled.</summary>
public sealed class TokenDefinitionsSection(ITemplateRenderer renderer) : IDbPackageSection
{
    public string? Render(ComponentSpec spec)
    {
        var tokens = spec.Tokens.Where(token => token.Enabled).Select(Describe).ToList();
        if (tokens.Count == 0)
        {
            return null;
        }

        return renderer.Render("db-tokens.imssql.sbn", new
        {
            ScriptGuid = spec.TokenScript.Guid,
            Tokens = tokens,
        });
    }

    private static object Describe(TokenSpec token) => new
    {
        Guid = token.TokenGuid,
        Word = XmlText.Attribute(token.Word),
        Name = XmlText.Attribute(token.Name),
        Desc = XmlText.Attribute(token.Description),
        token.BaseMask,
        token.ScriptParm,
        token.TokenCats,
        token.MergeCats,
        HelpText = XmlText.Text(token.HelpText),
    };
}

using System.Reflection;
using Scriban;
using Scriban.Runtime;

namespace EjComponentGenerator.Core.Generation;

public interface ITemplateRenderer
{
    /// <param name="templateName">File name of an embedded template, e.g. publish.bat.sbn.</param>
    /// <param name="model">Values exposed to the template, by their snake_case names.</param>
    string Render(string templateName, object model);
}

/// <summary>
/// Renders the templates embedded in this assembly. Templates are plain text with {{ }} blocks, so
/// the output stays exactly what the template says. Missing values are an error, never silent blanks.
/// </summary>
public sealed class TemplateRenderer : ITemplateRenderer
{
    private static readonly Assembly TemplateAssembly = typeof(TemplateRenderer).Assembly;

    public string Render(string templateName, object model)
    {
        var template = Template.Parse(ReadTemplate(templateName), templateName);
        if (template.HasErrors)
        {
            throw new InvalidOperationException(
                $"Template {templateName} has errors: {string.Join("; ", template.Messages)}");
        }

        var scripts = new ScriptObject();
        scripts.Import(model, renamer: member => ToSnakeCase(member.Name));

        var context = new TemplateContext { StrictVariables = true };
        context.PushGlobal(scripts);

        return template.Render(context);
    }

    private static string ReadTemplate(string templateName)
    {
        var resource = TemplateAssembly.GetManifestResourceNames()
            .SingleOrDefault(name => name.EndsWith("." + templateName, StringComparison.Ordinal))
            ?? throw new FileNotFoundException($"No embedded template named '{templateName}'.");

        using var stream = TemplateAssembly.GetManifestResourceStream(resource)!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static string ToSnakeCase(string name) =>
        string.Concat(name.Select((c, i) => i > 0 && char.IsUpper(c) ? "_" + char.ToLowerInvariant(c) : char.ToLowerInvariant(c).ToString()));
}

using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation.Generators;

/// <summary>
/// UserCodes/{table}.xml: the cache definition for each custom code table this package creates.
/// Tables that only reference an existing core table get no file.
/// </summary>
public sealed class CodeTableXmlGenerator(ITemplateRenderer renderer) : IFileGenerator
{
    public OutputFile Kind => OutputFile.CodeTableXml;

    public bool Applies(ComponentSpec spec) => spec.CodeTables.Any(table => table.Create);

    public IEnumerable<GeneratedFile> Generate(ComponentSpec spec) =>
        spec.CodeTables.Where(table => table.Create).Select(table => Render(spec.Identity, table));

    private GeneratedFile Render(ComponentIdentity identity, CodeTableSpec table)
    {
        var content = renderer.Render("code-table.xml.sbn", new
        {
            table.Name,
            CacheTableId = table.CacheTableId,
            RightId = table.RightId,
            Category = table.CodeMaintCategory,
            table.DisplayName,
            table.Description,
            table.HelpContext,
        });

        // The reference definition files have no byte-order mark, unlike the .imspkg files.
        return new GeneratedFile(
            ComponentPaths.In(identity, "UserCodes", FileName(table)),
            content,
            FileEncoding.Utf8,
            LineEnding.CrLf,
            Kind);
    }

    /// <summary>Shared with the app package, which lists each file as an asset.</summary>
    internal static string FileName(CodeTableSpec table) =>
        table.IncludeIdInFileName ? $"{table.Name}-{table.CacheTableId}.xml" : $"{table.Name}.xml";
}

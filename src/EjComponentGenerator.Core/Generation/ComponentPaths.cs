using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation;

/// <summary>
/// Where each file lives inside the destination folder. Mirrors the layout of the existing
/// components: PublishedIMS\All\Case Manager\Disposition\{Sentence|Judgment}\{Folder}\...
/// </summary>
public static class ComponentPaths
{
    public static string Root(ComponentIdentity identity) =>
        Path.Combine("PublishedIMS", "All", "Case Manager", "Disposition", identity.Kind.ToString(), identity.FolderName);

    public static string In(ComponentIdentity identity, params string[] parts) =>
        Path.Combine([Root(identity), .. parts]);
}

using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Generation;

/// <summary>
/// Package names, built in one place. Example: Tyler.Meridian.ILAWD.DispositionConfig.
/// The middle part is PackageBaseName when the user gave one, otherwise FileStem.
/// </summary>
public static class PackageNames
{
    /// <summary>Tyler.Meridian.ILAWD</summary>
    public static string Base(ComponentIdentity identity) =>
        $"{identity.PackagePrefix}.{Stem(identity)}";

    /// <summary>Tyler.Meridian.ILAWD.DispositionConfig</summary>
    public static string Config(ComponentIdentity identity) =>
        $"{Base(identity)}.DispositionConfig";

    private static string Stem(ComponentIdentity identity) =>
        string.IsNullOrWhiteSpace(identity.PackageBaseName) ? identity.FileStem : identity.PackageBaseName;
}

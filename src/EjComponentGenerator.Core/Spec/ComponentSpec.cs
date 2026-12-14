namespace EjComponentGenerator.Core.Spec;

/// <summary>
/// The single source of truth for one component. The UI edits it, the generator reads it,
/// and it is saved next to the output so a component can be reopened and regenerated.
/// Keep it stable: spec files on disk depend on it (bump <see cref="SchemaVersion"/> on breaking changes).
/// </summary>
public sealed record ComponentSpec
{
    public int SchemaVersion { get; init; } = 1;

    public ComponentIdentity Identity { get; init; } = new();
    public List<CaseCategory> CaseCategories { get; init; } = [];
    public PackagingSpec Packaging { get; init; } = new();
    public OutputSpec Output { get; init; } = new();
    public FeatureFlags Features { get; init; } = new();

    public List<FieldSpec> Fields { get; init; } = [];
    public List<RuleHook> Hooks { get; init; } = [];
    public List<CodeTableSpec> CodeTables { get; init; } = [];
    public List<CollectionSpec> Collections { get; init; } = [];
    public List<TokenSpec> Tokens { get; init; } = [];
    public TokenScriptSpec TokenScript { get; init; } = new();
    public MenuSpec Menu { get; init; } = new();
}

/// <summary>
/// Where the code tables appear under Configure / Dispositions / Codes / Components. All GUIDs are typed
/// by the user. The state group is shared by every component of that state, so its GUID is usually reused.
/// </summary>
public sealed record MenuSpec
{
    /// <summary>The "Components" folder every state group hangs off. Same value in all existing packages.</summary>
    public string ComponentsRootGuid { get; init; } = "f5b0553e-72f2-45e2-a970-c7316a2950ba";
    /// <summary>Title is the state name, e.g. Illinois.</summary>
    public MenuGroupSpec StateGroup { get; init; } = new();
    /// <summary>The group for this component or its case type, e.g. Civil.</summary>
    public MenuGroupSpec ComponentGroup { get; init; } = new();
    /// <summary>Entries that point at menu items of core code tables this component also uses.</summary>
    public List<MenuLinkSpec> Links { get; init; } = [];
}

public sealed record MenuGroupSpec
{
    public string Title { get; init; } = "";
    public string Guid { get; init; } = "";
}

public sealed record MenuLinkSpec
{
    /// <summary>Only used in the comment above the link, e.g. Support Types.</summary>
    public string Title { get; init; } = "";
    public string Guid { get; init; } = "";
    /// <summary>Id of the existing core menu item this link points to.</summary>
    public string ItemGuid { get; init; } = "";
}

/// <summary>The one VBS script that renders every token of this component (atlas:script).</summary>
public sealed record TokenScriptSpec
{
    public string Guid { get; init; } = "";
    public string ShortDescription { get; init; } = "";
    public string Description { get; init; } = "";
    /// <summary>
    /// Asset name, e.g. Tyler.Odyssey.ILAWDFormTokens.Script. The file is that name plus .vbs.
    /// Null uses Tyler.Odyssey.{package base}FormTokens.Script.
    /// </summary>
    public string? AssetName { get; init; }
}

public sealed record ComponentIdentity
{
    /// <summary>sbdataentrynum in atlas:dispcomp, at most 10 chars, e.g. NCCONF. Prefix of every field id.</summary>
    public string Code { get; init; } = "";
    /// <summary>desc in atlas:dispcomp, e.g. "CA Fee Calculation".</summary>
    public string DisplayName { get; init; } = "";
    public ComponentKind Kind { get; init; } = ComponentKind.Sentence;
    /// <summary>Two-letter state/client code used in paths, e.g. CA, IL, NC.</summary>
    public string StateCode { get; init; } = "";
    /// <summary>Full state name, used for the Configure menu group, e.g. California.</summary>
    public string StateName { get; init; } = "";
    /// <summary>Folder under Disposition/Sentence|Judgment, e.g. Confinement.</summary>
    public string FolderName { get; init; } = "";
    /// <summary>Name stem for packages and scripts, e.g. CAFeeCalculation. Need not match FolderName.</summary>
    public string FileStem { get; init; } = "";
    /// <summary>Package name prefix, e.g. Tyler.Meridian.</summary>
    public string PackagePrefix { get; init; } = "Tyler.Meridian";
    /// <summary>
    /// Middle part of package names, e.g. CATrafficReductions in Tyler.Meridian.CATrafficReductions.OdysseyVersion.
    /// Often differs from <see cref="FileStem"/>. Empty means use <see cref="FileStem"/>.
    /// </summary>
    public string PackageBaseName { get; init; } = "";
    /// <summary>Title shown on the screen header.</summary>
    public string ScreenTitle { get; init; } = "";
}

/// <summary>One casecat row. Each case category needs its own component GUID.</summary>
public sealed record CaseCategory
{
    /// <summary>CR, CV, FAM, PR, AP, PROS, PD ...</summary>
    public string Key { get; init; } = "";
    public string ComponentGuid { get; init; } = "";
}

public sealed record PackagingSpec
{
    /// <summary>Block installs on Odyssey versions at or below this (e.g. 2013.0.58). Empty = no gate.</summary>
    public string? MaxBlockedOdysseyVersion { get; init; }
    // File and asset names differ between the reference components (IL: X.xsl and XComponent.xsl;
    // CA: X.DispTab.xsl and X.IXML.xsl). Null means use the default convention (the IL style).
    public string? DisplayXslFileName { get; init; }
    public string? IxmlSourceFileName { get; init; }
    public string? IxmlAssetName { get; init; }
    /// <summary>Version shown in the install error ("prior to 2025.1.0"). Not derivable from the blocked version.</summary>
    public string? MinRequiredOdysseyVersion { get; init; }
    /// <summary>EJ_nnnn / project number used by publish.bat.</summary>
    public string EjNumber { get; init; } = "";
    public string ConsoleLabel { get; init; } = "";
    public string ConsoleGroup { get; init; } = "Case Manager/Sentence & Judgment Components";
    /// <summary>IL Criminal's publish.bat ends with a line break; IL Award's does not. Both exist, so it is a choice.</summary>
    public bool PublishBatEndsWithNewline { get; init; } = true;
    /// <summary>Other packages to pull in with exec lines (relative paths as typed by the user).</summary>
    public List<string> DependencyPackages { get; init; } = [];
    public bool OnLoadRequired { get; init; } = true;
    public bool ValidationRequired { get; init; } = true;
    public bool IsTermComponent { get; init; }
    public int SortOrder { get; init; } = 1;
}

public sealed record OutputSpec
{
    /// <summary>Folder the files are written into. Typed by the user.</summary>
    public string DestinationPath { get; init; } = "";
    public FileEncoding Encoding { get; init; } = FileEncoding.Utf8Bom;
    public LineEnding LineEnding { get; init; } = LineEnding.CrLf;
    /// <summary>Which files to write. Anything not listed is skipped.</summary>
    public HashSet<OutputFile> Files { get; init; } = [];
    /// <summary>If false, refuse to overwrite files that already exist in the destination.</summary>
    public bool OverwriteExisting { get; init; }
}

public sealed record FeatureFlags
{
    /// <summary>Adds the core CompCharges collection and the HasMultiCase_ hook (see CA Confinement/Detention).</summary>
    public bool MultiCaseSentencing { get; init; }
    /// <summary>Per-charge control grid built by XSL at load time (see CA Fee Calculation).</summary>
    public bool PerChargeGrid { get; init; }
    /// <summary>Ships a Public Access XSL package (see IL Criminal / IL Award).</summary>
    public bool PublicAccess { get; init; }
    /// <summary>Ships an IXML outgoing transform for integrations (atlas:cipconfig).</summary>
    public bool CipTransform { get; init; } = true;
    /// <summary>Adds the PRE script that logs a warning when a server has no role.</summary>
    public bool RoleWarningPre { get; init; }
}

/// <summary>
/// A generated skeleton hook. Business rules are not modelled; the dev fills the bodies.
/// Examples: EnableWhen, RequiredWhen, MutuallyExclusive, SumEquals, ComputeDate.
/// </summary>
public sealed record RuleHook
{
    public string Kind { get; init; } = "";
    public List<string> FieldNames { get; init; } = [];
    public string Note { get; init; } = "";
}

public sealed record CodeTableSpec
{
    /// <summary>Table name, e.g. uNCAddOrdr. No whitespace (a real one has a trailing space).</summary>
    public string Name { get; init; } = "";
    public string Namespace { get; init; } = "CustomJustice";
    public string DisplayName { get; init; } = "";
    public string Description { get; init; } = "";
    /// <summary>True when this package creates the table; false when it only references one.</summary>
    public bool Create { get; init; } = true;
    // All the IDs below are typed in by the user.
    public int? CacheTableId { get; init; }
    public int? RightId { get; init; }
    public int? RightGroupId { get; init; }
    public int? RightTypeId { get; init; }
    public string RightGroupDescription { get; init; } = "";
    /// <summary>grouphelpdesc, e.g. "The ability to Add, View, Modify and Obsolete X codes."</summary>
    public string RightGroupHelpDescription { get; init; } = "";
    public string HelpContext { get; init; } = "";
    public string CodeMaintCategory { get; init; } = "CMDISP";
    /// <summary>Menu entry text, e.g. "Inactive Reasons". Often the plural of <see cref="DisplayName"/>.</summary>
    public string MenuTitle { get; init; } = "";
    /// <summary>Id of the menu group this entry sits in. Should equal Menu.ComponentGroup.Guid.</summary>
    public string MenuGroupGuid { get; init; } = "";
    public string MenuItemGuid { get; init; } = "";
    /// <summary>CA names the file uCAConfTyp-816.xml (table-id suffix); IL and NC variants do not always.</summary>
    public bool IncludeIdInFileName { get; init; }
}

public sealed record CollectionSpec
{
    /// <summary>Singular item name, e.g. JailCredit. The collection class becomes c{Code}{Name}s.</summary>
    public string ItemName { get; init; } = "";
    public string TableName { get; init; } = "";
    public string Schema { get; init; } = "";
    public List<CollectionField> Fields { get; init; } = [];
    public int? SaveProviderId { get; init; }
    public int? LoadProviderId { get; init; }
    public string ModalTitle { get; init; } = "";
    /// <summary>Component GUID(s) this collection is registered against in sDispComponentExtCollection.</summary>
    public List<string> RegisterAgainstComponentGuids { get; init; } = [];
}

public sealed record CollectionField
{
    public string Name { get; init; } = "";
    public SqlType SqlType { get; init; } = SqlType.VarChar;
    public int? Length { get; init; }
    public bool Nullable { get; init; } = true;
    public ControlType Control { get; init; } = ControlType.TextBox;
    public string Label { get; init; } = "";
    public bool Required { get; init; }
    public string CacheTable { get; init; } = "";
}

public sealed record TokenSpec
{
    /// <summary>The merge word used in forms, e.g. NCCONFMaximum.</summary>
    public string Word { get; init; } = "";
    public string Name { get; init; } = "";
    public string Description { get; init; } = "";
    public string HelpText { get; init; } = "";
    public TokenKind Kind { get; init; } = TokenKind.Attribute;
    /// <summary>Field name(s) the token reads: one for most kinds, several for Duration.</summary>
    public List<string> FieldNames { get; init; } = [];
    /// <summary>
    /// The scriptparm string, e.g. "0,txtILAWDAdditionals". Its leading number is a case in the
    /// component's own token script, so the UI fills it in from <see cref="Kind"/> and the user may edit it.
    /// </summary>
    public string ScriptParm { get; init; } = "";
    public string TokenGuid { get; init; } = "";
    public string BaseMask { get; init; } = "8196";
    public string TokenCats { get; init; } = "1070";
    public string MergeCats { get; init; } = "1,26";
    public bool Enabled { get; init; } = true;
}

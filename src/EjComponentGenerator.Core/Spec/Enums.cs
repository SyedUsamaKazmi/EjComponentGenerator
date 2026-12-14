namespace EjComponentGenerator.Core.Spec;

/// <summary>Sentence components live under Disposition/Sentence, judgment ones under Disposition/Judgment.</summary>
public enum ComponentKind
{
    Sentence,
    Judgment,
}

/// <summary>
/// Every control type seen in the five reference components. The id prefix is the convention
/// used for field ids (prefix + component code + name, e.g. mskNCCONFMinimumYears).
/// </summary>
public enum ControlType
{
    TextBox,        // txt  tyl:textbox (single or multiline, optional pop-out editor)
    MaskedEdit,     // msk  tyl:maskededit (integer, currency, float, stdTime)
    DateBox,        // dbx  tyl:datebox
    Combo,          // cbo  tyl:combo (fixed options or a code table)
    CheckBox,       // chk  tyl:input type=checkbox
    RadioButton,    // rdo  input type=radio (grouped by name)
    MultiPicker,    // mpk  tyl:multipicker (multi-select over a code table)
    PartyPicker,    // sbx  tyl:sandbox (read-only, button opens the party dialog)
    Duration,       // msk* group: years/months/days(/hours) rendered as one row
}

public enum MaskKind
{
    Integer,
    Currency,
    Float,
    StdTime,
}

/// <summary>How a combo or multipicker gets its values.</summary>
public enum OptionSource
{
    /// <summary>Hard-coded tyl:option list (also needs mirroring in the XSLs and token script).</summary>
    Fixed,
    /// <summary>A cache table shipped by core (e.g. Justice.uSentStat). Not created by this package.</summary>
    ExistingCodeTable,
    /// <summary>A new custom code table created by this package (right, cache table, menu item, cds-system entry).</summary>
    NewCodeTable,
}

/// <summary>Token script "type" codes are defined per component, so each token carries its own kind.</summary>
public enum TokenKind
{
    Attribute,      // plain value
    Checkbox,       // 1/0 -> literal text
    Duration,       // years/months/days(/hours) text
    CodeLookup,     // code table description
    FixedComboText, // text for a hard-coded combo value
    Currency,
    Party,
    CollectionItem,
}

public enum SqlType
{
    Int,
    BigInt,
    VarChar,
    Date,
    DateTime,
    Money,
    Bit,
}

/// <summary>Output encodings seen in the reference components. IL's VBS is Windows-1252.</summary>
public enum FileEncoding
{
    Utf8Bom,
    Utf8,
    Windows1252,
}

public enum LineEnding
{
    CrLf,
    Lf,
}

/// <summary>Every file the generator can emit. The UI shows these as a checklist.</summary>
public enum OutputFile
{
    ScreenXml,
    ScreenScriptVbs,
    DisplayXsl,
    IxmlXsl,
    PublicAccessXsl,
    TokenScriptVbs,
    AppPackage,         // .imspkg
    DbPackage,          // .imssql
    PreCheck,           // .imspre
    PublicAccessPackage,
    RoleWarningPre,     // {Config}.imspre: logs a warning when the server has no role
    VersionGate,        // OdysseyVersion.imspre
    PublishBat,
    CodeTableXml,       // UserCodes/*.xml + cds-system.xml
    CollectionClassVbs,
    CollectionModalHtml,
    CollectionXsl,
    CollectionSql,      // table + Sel/Ins/UpdPK/DelPK
    CollectionProviders,// Save/Load site-configuration XML
    CollectionRegistration, // sDispComponentExtCollection.imssql
    H5Xml,              // H5 twins of the XML/XSL/HTM files
    SpecJson,
    ReadmeNotes,
}

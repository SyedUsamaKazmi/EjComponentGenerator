# Component anatomy

What a Case Manager disposition component is made of. Learned from five reference components
(local copies were in `.claude/scratch`; GitHub links in `compo.txt`):

| Component | Repo | Kind | Notes |
|---|---|---|---|
| Confinement | cj-nc @ 9de0ea5 | Sentence | 2 collections, 2 own code tables, CM tokens, CIP transform |
| ILCriminal | cj-il | Sentence | no collections, 1 code table, PA XSL, API packages, Windows-1252 VBS |
| CaliforniaJudgment | cj-ca | **Judgment** | 1 collection, party pickers, 3 case categories, 2 token sets |
| ConfinementAndDetention | cj-ca | Sentence | multi-case, 6 code tables, workflow DLL, XAP, version-swapped files |
| FeeCalculation | cj-ca | Sentence | dynamic per-charge controls built by XSL, calls assessment services |

Extra judgment sample read for the survey only: IL ILAward (`custext/il`, no DB objects).

## The component code

`sbdataentrynum` in `atlas:dispcomp` (at most 10 chars, padded to 10 for the `sDispComp` lookup),
e.g. `NCCONF`, `ILCRIMINAL`, `CAJUDGMENT`, `CACONDET`, `CAFEECALC`, `ILAWD`.
It prefixes every field id and suffixes every engine-called function.
Control id prefixes: `msk` masked edit, `cbo` combo, `txt` textbox, `dbx`/`db` datebox,
`chk`/`ch` checkbox, `rdo`/`opt` radio, `mpk` multipicker, `sbx` party picker.

## Engine hooks (found by name, defined in the screen VBS)

- `OnLoad_<CODE>(sDivID, oCaseXML, sEventID, bIsNew, oCompInst)` - run when `onloadrequired="true"`.
- `ValidateComponent_<CODE>(sDivID)` - run when `validationrequired="true"`; returns a boolean.
- Optional: `AddFormsXml_`, `EventType_OnChange_`, `EventDate_OnChange_`, `ComponentsCharge_OnClick_`,
  `ComponentRightClickDelete_OnClick_`, `ComponentDiv_OnDisable_`, `ComponentInstCharge_OnChange_`.
- At runtime control ids get a `container_N_` prefix. Helpers in `SentenceJudgmentCommonRoutines.vbs`:
  `ReturnDivID`, `ReturnOriginalID`, `RenameCollectionDivElement` (call first in OnLoad for collections),
  `SaveComponentValueDataToXML(oElement)` (writes the value to its `CompVal`).

## Storage

- Field values are generic name/value `CompVals`, registered by `<dispcompext fieldname=... hasusercode=... />`.
  No DB column per field. At least one `dispcompext` is required (FeeCalculation uses a `dummycontrol`).
- Only collections get real tables (state schema, e.g. `StateNorthCarolina`, `StateCalifornia`) with four
  stored procs `x_<Name>Sel/Ins/UpdPK/DelPK`, a Save and Load provider XML, and an
  `sDispComponentExtCollection` registration row (one per component GUID when shared).

## Files in a component folder

| File | Purpose | Always? |
|---|---|---|
| `*.DispositionConfig.imspkg` | assets to fixed `\CustomExtensions\...` paths, scripting, dependencies | yes |
| `*.DispositionConfig.imssql` | `atlas:dispcomp`, rights, cache tables, scripts, tokens, menu items | yes |
| `Screenbuilder/<Name>.xml` | screen layout (`tyl:` controls) | yes |
| `Scripts/<Name>.vbs` | OnLoad / validation / handlers | yes |
| `XML/<Name>.DispTab.xsl` (or `<Name>.xsl`) | Case Manager display | yes |
| `XML/*.IXML.xsl` or `*Component.xsl` | integration outgoing transform (`atlas:cipconfig`) | most |
| `Tyler.Odyssey.*Tokens.TokenScript.vbs` | token value script | if tokens |
| `*.imspre`, `OdysseyVersion.imspre` | version gate / role warning | optional |
| `*PA.imspkg`, `*PA.xsl` | Public Access | optional |
| `UserCodes/*.xml`, `cds-system.xml` | code table definitions | if new code tables |
| `Database/*.imssql`, `Site Configuration/*.xml`, `Modals/*.htm`, collection VBS/XSL | collections | if collections |
| `H5/...` | JS and XML twins; the JS is machine translated from the VBS | about half of components |
| `publish.bat` | sets ProjectNumber (EJ_nnnn), ConsoleLabel, ConsoleGroup | yes |

## Tokens

Each token: GUID, `word`, `name`, `desc`, `clientscriptid` (the token script GUID), `basemask`,
`scriptparm`, `tokencats`, `mergecats`, `helptext`. **`scriptparm` meaning is defined by each
component's own token script**, not a shared framework. Seen combinations:
- Sentence: `basemask 8196/8197`, `tokencats 1070`, `mergecats 1,26` or `1` (CM variants: `4`/`1118`/`41`).
- Judgment: `basemask 8193/8196`, `tokencats 1055`, `mergecats 2,4,6` or `2,6`.
Present as presets in the UI with editable numbers.

## Case categories

Sentence: `CR` (95 components), `PROS`, `PD`, a few `PR`/`FAM`/`CV`. Judgment: `FAM`, `CV`, `PR`, `AP`, `CR`.
Each category has its own component GUID.

## Controls and attributes

`maskededit` (masks: integer, currency, float, stdTime), `combo` (fixed `tyl:option` or `tyl:cachefilter`),
`input` checkbox/radio, `textbox` (single/multiline, `editicon`, `titlebar`), `datebox`,
`multipicker` (over a code table), `sandbox` (party picker, opens a dialog), plus plain `button`/`img`
for collection add buttons. H5 uses `tyl-` elements and event handlers named `_<id>_<event>_invoke`.
Common attributes: `id`, `tabindex`, `required`, `errorlabel`, `errortag`, `style`, `onvalidationcomplete`.

## Known bugs in the hand-written code (do not copy)

- NC `ValidateComponent_NCCONF`: `bErrorState = bErrorState And ...` starting False can never become True.
- IL `ValidateRequiredControls`: `bValidate = Not(...)` overwrites earlier results.
- CA Judgment `ValidateStatusControl`: `bErrorState = true ... Or` almost always passes.
- NC imssql has `cachetablename="uNCAddOrdr "` with a trailing space.

## Packaging conventions

- Option values hard-coded in a combo are repeated in the screen XML, display XSL, IXML XSL and token script.
  Generate all four from one list.
- `.imspkg` assets target `\CustomExtensions\Webs\Dispositions\ScreenBuilder|Scripts|XSL|Modals\Components\<ST>\<Sentence|Judgment>`
  (plus `\Webs\H5\...` twins) and `\CustomExtensions\Binary\Site Configuration\CaseManagement\...`.
- Wrappers: `atlas:dirfixup` (code table defs), `atlas:cipconfig` (IXML XSL), COM shutdown + `RecordIISResetRequest` script.
- Encoding: most files are UTF-8 with BOM and CRLF; IL's VBS is Windows-1252.
- Shared per-state `UserCodes` packages own code tables used by several components.
- `publish.bat` is identical across components except `ProjectNumber`, `ConsoleLabel`, `ConsoleGroup`.

## H5 files versus the files outside `H5/` (compared 2026-12-14)

Compared every H5 file with its counterpart in CA ConfDet, CA Judgment, NC Confinement and IL Criminal
(FeeCalculation has no H5 folder). Line counts and changed lines range from 77 (a small XSL) to 962
(CA ConfDet screen), so an H5 file is not a copy of its WPF file.

**H5 files are machine translated.** Each starts with a `DO NOT REMOVE OR ALTER THIS COMMENT` header:
`TranslatedBy: Tyler.VbsToJs.exe - Version 1.0.8909.19500`, `SourceFile` (repo path of the WPF file) and
`SourceHash`. **`SourceHash` is the base64 SHA-256 of the raw bytes of the WPF source file** (checked on
CA Judgment's screen XML: exact match; hashing LF-normalised text or UTF-16 does not match). The header
is an XML comment (`<!-- -->`) in xml/xsl/htm and a `/* */` block in js.

| Area | Outside `H5/` | Inside `H5/` |
|---|---|---|
| Control elements | `tyl:maskededit`, `tyl:combo`, `tyl:option`, `tyl:input`, `tyl:textbox`, `tyl:sandbox`, `tyl:cachefilter` | same names with a hyphen: `tyl-maskededit`, ... (`tyl:screen` and `tyl:section` keep the colon) |
| Row CSS classes | plain `<tr>`; header `ssListHeader` | data rows `ssRowInheritedPadding`; header `ssListHeaderInheritedPadding` |
| Checkbox / radio classes | radio `ssRadio` | adds `WithLabel`: radio `ssRadio WithLabel`, checkbox `WithLabel` |
| Event wiring | inline VBScript: `onbuttonclick="VBScript: Call OnClick_sbx...(me)"`, `onvalidationcomplete="VBScript: Call SaveComponentValueDataToXML(me)"` | handler name only: `onbuttonclick="_sbx..._onbuttonclick_invoke"`; a `<tyl-script type="text/javascript">` block at the top of the section defines each `_<id>_<event>_invoke(evt)` function (`evt.target` replaces `me`; checkbox clicks pass `element`) |
| Script references | `<script language="VBScript" src="/CustomExtensions/Dispositions/Scripts/Components/..x.vbs">`; `/CaseManagement/Parties/Scripts/PartyPicker.vbs`; `/Party/Scripts/PartySearchModal.vbs` | `<script src="/CustomExtensions/H5/Dispositions/Scripts/Components/..x.js" type="text/javascript">`; `/H5/CaseManagement/Parties/Scripts/PartyPicker.js`; `/H5/Party/Scripts/PartySearchModal.js` |
| XML declaration | `<?xml version="1.0"?>` or none | `<?xml version="1.0" encoding="utf-8"?>` |
| XML serialisation | hand spacing | re-serialised: `<x/>` becomes `<x />`, `style="padding-left:23px;"` becomes `style="padding-left: 23px"` (spaces after colon, trailing `;` dropped), multi-line `<xsl:stylesheet>` attributes joined on one line, `'` quotes in `xsl:param` become `"`, `>` in a test becomes `&gt;` |
| CSS values | `cursor: hand`, `width:*px` | `cursor: pointer`, `width:auto` |
| Content edits | | `&nbsp;` text nodes emptied; `height: 6px` becomes `height: 0px` on a spacer cell; CA Judgment DispTab adds `style="padding-left:52px"` to every `{$textClass}` cell. These look like deliberate H5 layout fixes, not translation |
| Modal `.htm` | `<?import namespace="tyl" ...>`, `/Common/css/*.css`, `/Common/Scripts/*.vbs`, inline VBScript block | `<html>` wrapper; `/H5/Common/css/*.css` plus `OdysseyAdditional.1.css` and `.3.css`; `/H5/Common/Scripts/Global.js`, `TylBehaviorBase.js`, one `Tyl*Behavior.js` per control used, `IIF.js`, `Validate.js`, `BuildAuditTip.js`, `DialogUI.js`; script is JS |
| Scripts | `.vbs`, `Const NAME   = "x"` with aligned `=` | `.js`, `const NAME = "x";` (alignment dropped); dialog paths gain `/H5/`: `/CustomExtensions/H5/Dispositions/Modals/...` |
| Package assets | `\CustomExtensions\Webs\Dispositions\ScreenBuilder\Components\<ST>\<Kind>\...` | `\CustomExtensions\Webs\H5\Dispositions\ScreenBuilder\Components\...` with asset names suffixed `-H5` (screen) or ending `.js`; sources are under `H5\ScreenBuilder|Scripts|XML|Modals` |
| Extra files | | `Scripts/*.MultiCaseTrue.js` and `.MultiCaseFalse.js` (CA ConfDet, version-swapped) |
| Encoding seen | screen xml and DispTab xsl: no BOM, CRLF | no BOM, CRLF (js starts `/*` + CR). The "most files UTF-8 with BOM" note above does not hold for these samples; check per file type before choosing an encoding |

**Not compared yet (still to do before writing the H5 generators):** attribute-by-attribute changes inside
each control (e.g. `onValidationComplete` casing varies between `_..._onValidationComplete_invoke` and
`..._onvalidationcomplete_invoke` in the same file); the full VBS-to-JS statement translation (only the
header and constants were read); the NC Confinement and IL Criminal screens in detail (only line counts).

**Consequence for the generator:** the H5 twins cannot be produced by editing text of the WPF output. Either run
`Tyler.VbsToJs.exe` on the generated WPF files (it also writes the header and hash), or write a second
template set for H5. See DECISIONS #12 (still open: is the exe available?).

**Owner decision (2026-12-14):** the generator does not write the H5 header or `SourceHash`. They are left
empty and `Tyler.VbsToJs.exe` fills them in (DECISIONS #19). The hash finding above is kept for reference only.

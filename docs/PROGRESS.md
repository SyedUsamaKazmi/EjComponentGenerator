# Progress log

Newest first. Update at the end of every session: what was done, why, what is next.

## 2026-12-14 - Session 2: screen XML, H5 findings

**Owner decisions this session** (in DECISIONS #18, #19)
- Screen XML, VBS and XSLs use a clean standard layout generated from the field list; empty hooks for logic. The byte-exact acceptance test stays on the packaging/registration files. IL Award's screen files are hand laid out and its VBS has hand-written logic, so they cannot match byte for byte.
- The generator does not write the H5 header or `SourceHash`; `Tyler.VbsToJs.exe` adds them.

**Done**
- `Generation/Generators/Screen/`: `ScreenModel` (rows, sections, options, duration parts) and `ScreenModelBuilder` (the one place that sets screen attribute order and default widths). 19 tests.
- `ScreenXmlGenerator` + `Templates/screen.xml.sbn`: `Screenbuilder/{FileStem}.xml`, UTF-8 without BOM, CRLF, 2-space nesting, one table per section. Handles text box, masked edit, date box, combo (fixed list or code table), multipicker, checkbox, radio, party picker, duration group. Registered in `GeneratorSet`. Locked by a fixture, `Golden/Generated/screen-sample.xml` (this fixture is the tool's own reviewed output, not a copy of a real file).
- Compared every H5 file with its non-H5 counterpart in four references; findings in `COMPONENT-ANATOMY.md` ("H5 files versus the files outside H5/").
- `VbsText` (escaping for generated VBS), `Generators/Vbs/ScreenScriptModel` + builder, `ScreenScriptGenerator` + `Templates/screen-script.vbs.sbn`: `Scripts/{FileStem}.vbs` with `OnLoad_<CODE>`, `ValidateComponent_<CODE>` (starts True, ANDs each required control), party picker handlers and shared party helpers (only when a party picker exists), and one empty function per rule hook. UTF-8 no BOM, CRLF. Registered in `GeneratorSet`. Fixture `Golden/Generated/screen-script-sample.vbs`.
- 249 tests pass.

**Noticed, not fixed**
- Combo `CacheFilter` (`ChoiceOptions.CacheFilter`) is not emitted on the screen; the attribute name is not known yet.
- Radio buttons and checkboxes get no click hook in the VBS (no reference behaviour is modelled yet).
- The VBS and screen XML are always UTF-8 without BOM; `OutputSpec.Encoding` is not used by any generator yet, and IL Criminal's VBS is Windows-1252.
- Old note "most files are UTF-8 with BOM" is wrong for the screen XML, DispTab XSL and VBS samples (no BOM). Check encoding per file type.


**Paused here (2026-12-14), resume with the display XSL**
- State: build green, 249 tests pass, nothing half done. Repo moved to `...\GitHub\EjComponentGenerator\EjComponentGenerator` (git, no commits yet; the owner commits).
- Generated so far: packaging and registration files (byte-exact against IL Award), screen XML, screen VBS.
- Next step, small and on its own: display XSL (`Output.Files` entry `DisplayXsl`). Follow the same pattern as the screen generators: model + builder with tests, then template + generator + fixture, then register in `GeneratorSet`. Reference for the shape: `XML/IL_MonetaryAward.xsl` and `CAJudgmentComponent.DispTab.xsl` (template match is `CompInst[@DispCompTypeCode = '<CODE>']/CompVals`, values read from `CompVal[@FieldName='<id>']`). Field ids and option lists must come from the same model as the screen (DECISIONS: one owner per value).
- Then: IXML XSL, Public Access XSL, token script VBS, collections, H5, Web UI.
- Open owner questions: is `Tyler.VbsToJs.exe` available (DECISIONS #12)? Are the `Golden/` fixtures (real Tyler files) allowed in the repo the owner commits to?
**Next**
1. (done) Screen VBS skeleton.
2. Display XSL, IXML XSL, Public Access XSL, token script VBS.
3. Collections (class, modal, XSL, SQL, providers, registration).
4. H5 twins (needs the second template set or the VbsToJs tool; see DECISIONS #12, #19).
5. Web UI wizard.

The entries below are from Session 1. Its "Not done / Next" lists at the bottom are out of date.

## 2026-12-11 - Session 1: scaffold and spec model

**Done**
- Created the solution: `Core` (library), `Web` (Blazor Server, interactive server), `Core.Tests` (xUnit). All net10.0.
- Added packages: Scriban (templates) to Core, NSubstitute to the tests.
- Wrote the spec model in `Core/Spec`:
  - `Enums.cs`: component kind, control types, masks, option sources, token kinds, SQL types, encodings, and the `OutputFile` list that drives the UI file checklist.
  - `ComponentSpec.cs`: identity, case categories, packaging, output, feature flags, fields, hooks, code tables, collections, tokens.
  - `SpecSerializer.cs`: JSON save/load; enums stored as strings.
- Tests: spec round trip, enums as strings, empty file rejected (3 passing).
- Wrote the docs in this folder.

**Why**
The spec is the single source of truth. The UI edits it, the generator reads it, and saving it lets a component be regenerated later. Building it first means the UI and the templates both have a fixed target.

**Later in the same session**
- Switched tests from xUnit to NUnit 4.4 (NUnit.Analyzers + NUnit3TestAdapter). NuGet defaulted to NUnit 5.0.0, so it is pinned to 4.4.0.
- Split `FieldSpec`: control-specific settings moved into `TextOptions`, `MaskOptions`, `ChoiceOptions`, `RadioOptions`, `CheckOptions`, `DurationOptions` (was one flat record with many unrelated properties). Spec JSON written before this change will not load; there are none yet.
- Split file access out of `SpecSerializer` (now pure JSON). Added `IFileSystem`, `DiskFileSystem`, `ISpecRepository`, `FileSpecRepository`.
- Added `FieldIdConvention` (the only place field ids are built).
- Added `docs/WORKING-RULES.md` after the owner asked for small, safe changes.
- 20 NUnit tests pass: serializer, id convention, repository (NSubstitute fake file system).

**Validation (same session, after the owner said to continue unattended)**
- `Validation/`: `ISpecRule`, `SpecValidator`, `ValidationIssue`, `ValidationResult`, `NamePatterns`.
- Rules, each with tests: `IdentityRule`, `FieldsRule`, `CaseCategoriesRule`, `OutputRule`. 68 tests pass.
- Still to add: packaging/version gate, code tables (IDs required when `Create`), collections, tokens (fields exist, unique words).

**New requirement: byte-exact acceptance test**
The owner will generate one of the simplest reference components, overwrite the real one in git, and expects the only diff to be IDs. See DECISIONS #14.
Consequences to design for:
- Golden tests must compare bytes, not structure: BOM, CRLF, trailing newline, attribute order and spacing all matter. The reference files must be copied into `tests/.../Golden/` as fixtures, with GUIDs/IDs replaced by placeholders.
- Hand-aligned whitespace in the originals (for example the aligned columns in `CAFeeCalculation` `.imspkg`) has to be reproduced, so the templates are written to match one reference, not "in the spirit of" it.
- Hand-written logic cannot be generated. Files with real business logic (for example `CAFeeCalculation.vbs`, 35 KB) will differ unless the spec carries that logic verbatim.

**Generation foundation (same session)**
- Validation rules complete: Identity, Fields, CaseCategories, Output, CodeTables, Tokens, Collections (each with tests).
- `Generation/`: `GeneratedFile` (path, content, encoding, line ending), `FileBytes` (BOM, CRLF/LF, Windows-1252), `ITemplateRenderer`/`TemplateRenderer` (Scriban, embedded `.sbn` templates, strict variables), `IFileGenerator`, `ComponentPaths`, `PublishBatGenerator`.
- First **byte-exact golden test** passes: `publish.bat` generated from IL Criminal's values equals the real file. Fixtures live in `tests/.../Golden/<Component>/`.
- 120 tests pass.

**Findings while matching the real files (they affect the acceptance test)**
- The five components do not share one formatting style. Examples: `.imspkg` in IL has a trailing space after `<exec .../>`, FeeCalculation aligns attribute columns by hand, some `.imspre` files have a BOM and some do not, `publish.bat` endings differ by one blank line. So "byte-exact" can only be achieved per chosen reference component, not for all five at once.
- Files that contain real business logic (the screen VBS, XSLs with rules) cannot be generated from fields. For those, a clean git diff needs either the logic carried verbatim in the spec or those files left out of the comparison.
- Waiting on the owner: which component is the acceptance target, and which files are in the comparison. Generators for the packaging files will be written against that choice.

**Generators done, each proven byte-for-byte against a real file (135 tests passing at this point)**
- `PublishBatGenerator` (IL Criminal), `VersionGateGenerator` (CA Judgment, NC Confinement), `CodeTableXmlGenerator` (CA ConfDet, IL Award), `CdsSystemGenerator` (IL Criminal; identical in IL Award and CA ConfDet).
- Spec additions made along the way: `PackageBaseName`, `MinRequiredOdysseyVersion`, `DisplayXslFileName`, `IxmlSourceFileName`, `IxmlAssetName`, `CodeTableSpec.IncludeIdInFileName`.
- Reference files are copied into `tests/.../Golden/<Component>/`. Component folders so far: IlCriminal, IlAward, CaJudgment, CaConfDet, NcConfinement.
- New defect logged: #6 (`uILCSAdmin.xml` names its cache segments after another table).
- Note: NC Confinement's `cds-system.xml` is the same text but has no final newline; the other three are identical to each other. Using the majority form.

**Packages (147 tests passing)**
- `PackageNames` builds package names in one place (`Tyler.Meridian.ILAWD.DispositionConfig`), using `PackageBaseName` or falling back to `FileStem`.
- `PublicAccessPackageGenerator` (`...ConfigPA.imspkg`) is proven byte-for-byte against IL Award. It applies only when `Features.PublicAccess` is on.
- `AppPackageGenerator` (`....DispositionConfig.imspkg`) is proven byte-for-byte against IL Award. It covers the cds-system asset, one dirfixup asset per created code table, the CIP transform and the three web assets.
- The IL Award reference has two whitespace quirks that the template keeps on purpose: line 9 is two spaces and line 17 ends in two spaces. The Write tool strips them, so edit this template with `sed` or check `grep -c ' $'` (it must print 2) after changing it.
- **Not in the app package yet** (IL Criminal has them): dependency `<exec>` lines, the H5 asset block, `atlas:flushcache`, and the optional pieces selected by `Features.CipTransform = false`. The IL Criminal reference also differs in its CIP asset names, so those need their own golden fixture before they are added.
- `CodeTableXmlGenerator.FileName` is now `internal` so the app package lists the same file names.

**DB package `.imssql` (176 tests passing)**
- `DbPackageGenerator` joins sections in order (blank line between each, then `</package>`), proven byte-for-byte against IL Award **from a spec file** (`Golden/IlAward/spec.json`), not from hand-built objects.
- Sections live in `Generation/Generators/Db/`, one class each, each proven against its own lines of the real file: `RightsAndCacheSection` (1-8), `TokenScriptSection` (10-13), `TokenDefinitionsSection` (15+), `ComponentRegistrationSection` (68-91), `MenuSection` (93-120). New sections implement `IDbPackageSection` and are added in `DbPackageGenerator.Create`.
- All user-typed text goes through `XmlText` before reaching a template. Templates never escape.
- Spec additions: `TokenScriptSpec`, `MenuSpec` (+ `MenuGroupSpec`, `MenuLinkSpec`), `TokenSpec.ScriptParm`, `CodeTableSpec.MenuTitle`, `CodeTableSpec.RightGroupHelpDescription`, `FieldSpec.IdPrefix`.
- `FieldSpec.IdPrefix` exists because IL Award names its date boxes `dbILAWD...`; every other reference uses `dbx`. Null means use the convention.
- `spec.json` was produced by reading the real `.imssql` (script kept at `.claude/scratch/make-ilaward-spec.ps1`), so token text is copied exactly. Two things were filled in by hand: the titles of the two menu links, which exist only in comments in the real file.
- The `dispcompext` rows use one space before `hasusercode`. Other references align the columns by hand; this is formatting and is not reproduced.
- **Not covered yet:** collection registration rows, `atlas:flushcache`, `atlas:cipconfig`/`dirfixup` blocks inside the DB package (CA ConfDet has them), the sentence-token variants (duration tokens, `Duration` scriptparm suffix), and menu groups for components with several code tables or several groups.
- **A mistake worth remembering:** an Edit used `old_str`/`new_str` (the Artifact tool's names) and added a duplicate test; the build caught it. Use `old_string`/`new_string` with Edit.

**End-to-end acceptance for IL Award, packaging files (204 tests passing)**
- `GeneratorSet` is the single list of generators and validation rules. `ComponentGenerationService` validates, then runs only the generators the user selected (`Output.Files`) that apply. `FileWriter` writes all-or-nothing and respects `OverwriteExisting`.
- `IlAwardAcceptanceTests` generates from `Golden/IlAward/spec.json` and compares 7 files byte for byte with the real component: `.imspkg`, `.imssql`, `.imspre`, `PA.imspkg`, `publish.bat`, `uInactvRsn.xml`, `cds-system.xml`. This is the owner's acceptance test, for the files generated so far.
- `RoleWarningPreGenerator` (new `OutputFile.RoleWarningPre`) and `PackagingSpec.PublishBatEndsWithNewline` were added to match IL Award exactly.
- The test caught three real problems that unit tests had missed, all fixed: file stems may contain underscores (`IL_MonetaryAward`), IL Award's text boxes use the `msk` id prefix, and the fixture's tokens named fields by full id instead of short name.
- **Still not generated (so not in the acceptance test):** screen XML, screen VBS, display XSL, IXML XSL, Public Access XSL, token script VBS, collections, H5 twins.
- **Findings about IL Award itself, for the owner:** three of its text boxes are `tyl:textbox` controls named `msk...` (ReleaseBook, Page, PropertySale), so the prefix does not say the control type there. The generator supports this with `FieldSpec.IdPrefix`. The IL Award menu has two links whose titles exist only in comments.

**Style rule added**
- Owner rule: nested content in generated code is indented exactly 2 spaces per level. Recorded in `docs/GENERATED-CODE-STYLE.md`. The existing `publish.bat` template already follows it.
- Next for this rule: add an indentation check (a test helper that scans generated VBS/JS/XML and reports lines that break the 2-space nesting), then run it over every generator's output.
- Open: I assumed the rule is for generated output only and left the generator's own C# at 4 spaces. If it should apply to the C# too, say so; it would be a separate, whole-repo change.

**Process note**
The framework swap, the `FieldSpec` split and the serializer split were done as one batch, and the build was red in between (the old xUnit test file did not compile). That goes against the new working rules. From here each of those would be its own step with build and test after it.

**Not done / known gaps**
- No templates or generators yet.
- The Web project is still the default Blazor template.
- `.gitignore` is generated (dotnet standard + `out/`). The folder is not a git repo yet; the owner is creating it.
- The Web project has not been built or run since scaffolding; check it builds with the Core reference (the solution build passes).
- The spec has no validation yet (code at most 10 chars, ids unique, tab order, etc.).

**Next (in this order)**
1. Add validation for the spec (code length, unique field names, required IDs for chosen files).
2. Define `IPackageGenerator` so OCA/CBR generators can be added later, and a `ComponentGenerator` that renders a list of `GeneratedFile(path, content, encoding)`.
3. Templates, simplest first: `.imspkg`, `.imssql` (dispcomp + dispcompext), `.imspre`, `publish.bat`.
4. Templates: screen XML, display XSL, IXML XSL, screen script VBS (OnLoad/Validate skeleton), token script and token definitions.
5. Code tables, then collections (class, modal, XSL, SQL, providers, registration), then per-charge grid and multi-case.
6. Golden tests: generate each of the five reference components from a spec and compare structure to the real files.
7. UI: wizard (identity -> case categories -> fields -> tokens/code tables/collections -> files and destination -> preview -> write).
8. H5: decide on `Tyler.VbsToJs.exe`, then H5 XML/XSL twins.

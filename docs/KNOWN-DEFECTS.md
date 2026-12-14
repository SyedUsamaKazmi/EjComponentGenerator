# Known defects in existing components

The generator reproduces the reference components exactly, **except** for the defects below
(see DECISIONS #15). Every deliberate difference from a reference must be listed here with the
reason, so a git diff against a real component can be explained line by line.

Rule for adding an entry: it must be a real fault (wrong result, typo in a name, whitespace in an
identifier). Style, spacing and naming preferences are not defects and must be copied as they are.

| # | Where it appears | What is wrong | What the generator does | Found in |
|---|---|---|---|---|
| 1 | `ValidateComponent_NCCONF` | `bErrorState = bErrorState And ...` starts False, so it can never become True; only `ShellMessages.Count` decides | Generated validation uses `Or` so a failed control marks the component invalid | NC Confinement |
| 2 | `ValidateRequiredControls` | `bValidate = Not(...)` overwrites earlier results, so only the last control counts | Accumulates with `And` across all controls | IL Criminal |
| 3 | `ValidateStatusControl` | `bErrorState = true ... Or` is almost always true/passes regardless of input | Same accumulation as #1 | CA Judgment |
| 4 | `.imssql` cache table | `cachetablename="uNCAddOrdr "` has a trailing space | Names are validated to have no whitespace (`CodeTablesRule`) | NC Confinement |
| 5 | `CAFeeCalculation.vbs` `GetFinancialCatID_CAFEECALC` and `BuildCMServicesTransAction_CAFEECALC` | The same `GetCodes` call is made twice, with a comment "remove after development is done" | Not applicable: hand-written logic is not generated | CA Fee Calculation |

| 6 | `UserCodes/uILCSAdmin.xml` | The table is `uILCSAdmin` but both `CacheSegment` elements are named `uInactvRsn` (copied from another table). The cache would read the wrong table's segments | The segment names are always the table's own name | IL Criminal |

## Not defects (copied as they are)

- Hand-aligned whitespace in `.imspkg`/`.imssql` attributes.
- Mixed casing of attributes (`onValidatiOnComplete`, `tabIndex`/`tabindex`) where the engine accepts both.
- Windows-1252 encoding of IL's VBS (an encoding setting, not a fault).
- Commented-out code left in hand-written scripts.

## Open: needs the owner's call

- The hook for a duration group differs between components (`ValidateYearMonthDaysHoursControls_<CODE>` in IL, none in NC).
  Is it a convention to generate or a one-off?

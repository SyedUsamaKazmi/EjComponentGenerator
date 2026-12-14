# Generated code style

Rules for everything the generator writes (VBS, JS, XML, XSL, SQL, batch). Owner rule, 2026-12-11.
Templates must follow these; golden tests catch drift.

## Indentation

- Everything inside a block is indented **2 spaces more than its parent**, at every level.
- Spaces only, never tabs.
- A block is anything that opens and closes: `Function`/`Sub`/`Class`, `If`/`ElseIf`/`Else`,
  `For`/`For Each`/`While`/`Do`, `Select Case`/`Case`, `With`, and in XML/XSL any element that
  contains child elements.

```vbscript
Function Example(oField)
  If oField.Checked Then
    Call DoSomething(oField)
  Else
    Call DoSomethingElse(oField)
  End If
End Function
```

```xml
<tyl:section id="CODE">
  <table>
    <tr>
      <td></td>
    </tr>
  </table>
</tyl:section>
```

Notes
- `Else`, `ElseIf` and `End If` line up with their `If`. `Case` lines are indented 2 from `Select Case`,
  and the body of each `Case` is 2 more.
- Continuation lines (a statement split with `_`) are indented 2 from the start of the statement.
- This matches the existing components, so following it does not create diffs against the references.
  Where a reference breaks the rule (hand-aligned columns in an `.imspkg`, for example), the golden
  test for that reference keeps the reference's layout and the exception is noted in the test.

## Scope

This applies to generated output. The generator's own C# source follows normal .NET style
(4 spaces) unless the owner says otherwise.

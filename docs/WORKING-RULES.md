# Working rules

These rules are mandatory for every change, by a human or by AI. They exist because large,
"while I'm here" edits broke working code. Read this before changing anything.

## 1. Keep every change small
- One change = one purpose. A bug fix does not also rename, reformat, reorganise or "tidy" anything.
- Touch the fewest files possible. If a change needs more than a handful of files, split it into steps
  and finish each step (build + tests green) before starting the next.
- Never rewrite a file to change a few lines. Edit the lines.
- Do not change a public type's shape (rename a property, move a member, split a record) in the same
  step as anything else. Shape changes are their own step, with callers fixed in that step only.

## 2. Never leave the build red
- Build and run the tests after every step, not at the end of a batch.
- If a step breaks the build, fix or revert that step before doing anything else.
- Do not stack a second change on top of a failing first one.

## 3. No silent side effects
- If fixing X reveals that Y is inconsistent, **report Y, do not fix it** in the same step.
  Record it in `docs/PROGRESS.md` under "Noticed, not fixed" and raise it with the owner.
- Never change generated-output formats, spec JSON property names, or enum member names without
  a spec `SchemaVersion` bump and a migration note. Saved specs must keep loading.

## 4. Design so things cannot break easily
- Depend on interfaces for anything touching disk, time, or randomness (`IFileSystem`, ...). Tests
  use fakes, never the real disk.
- A generator takes a `ComponentSpec` and returns files in memory. It does not write to disk. A
  separate writer does that. Generators can then be tested with plain assertions.
- Generated text has one owner. A value that appears in several output files (for example a
  combo's options, which are repeated in screen XML, display XSL, IXML XSL and the token script)
  is produced from one model, never retyped in each template.
- Ids come from `FieldIdConvention` only. Never build a control id by string concatenation elsewhere.
- Validate the spec before generating. Refuse to generate an invalid spec with a clear message.
- Prefer small immutable records and pure functions. No static mutable state.

## 5. SOLID and code smells
- Single responsibility: one reason to change per class. Split serialization from file access,
  generation from writing, validation from generation.
- Open/closed: new package types (OCA, CBR, ...) and new output files are added by adding a class that
  implements an interface, not by editing a growing `switch`. Existing generators stay untouched.
- Liskov and interface segregation: small interfaces (`IFileSystem`, `ISpecRepository`).
- Dependency inversion: constructors take interfaces; composition happens in one place (the web
  project's startup).
- Avoid: long methods, long parameter lists, primitive obsession (use records/enums), duplicated
  literals, boolean flag parameters, deep nesting, commented-out code, magic strings (use constants
  or enums), catching and swallowing exceptions.

## 6. Tests (NUnit 4)
- Every new class gets tests in the same step that adds it.
- One behaviour per test; name tests `Method_Condition_ExpectedResult`.
- Use the constraint model: `Assert.That(actual, Is.EqualTo(expected))`.
- Use `[TestCase]` for tables of inputs, `Assert.Multiple` when checking several properties of one result.
- Use NSubstitute for fakes. Do not read or write the real disk in unit tests.
- Golden tests: generate each of the five reference components from a spec and compare structure
  to the real files. A generator change that alters golden output must be deliberate and explained.
- Do not weaken or delete a test to make it pass. Fix the code, or discuss the test.

## 7. Process for each change
1. State what will change and why, in a sentence, before editing.
2. Make the smallest edit.
3. Build and test.
4. Update `docs/PROGRESS.md` (done / why / next / noticed-not-fixed).
5. Commit is done by the owner, not by AI.

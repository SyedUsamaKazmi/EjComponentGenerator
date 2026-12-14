# EJ Component Generator

A local web app that generates the boilerplate for Enterprise Justice (Odyssey) Case Manager
**disposition components** (sentence and judgment) from a form. The developer then fills in the
business-rule bodies.

It is a plain deterministic code generator: fixed templates, no AI at runtime. AI was only used to
build it. Output must look like the existing components (naming, structure, packaging).

Later it will grow to cover other package types (OCA, CBR, ...). See `docs/DECISIONS.md`.

## Run

```
dotnet run --project src/EjComponentGenerator.Web
dotnet test
```

## Layout

| Path | What |
|---|---|
| `src/EjComponentGenerator.Core` | Spec model, templates, generators (no UI) |
| `src/EjComponentGenerator.Web` | Blazor Server UI |
| `tests/EjComponentGenerator.Core.Tests` | NUnit 4 tests (NSubstitute for fakes) |
| `docs/` | Read these first when resuming work |

## Docs (start here)

- `docs/PROGRESS.md` - what has been done, why, and what is next. Update it every session.
- `docs/WORKING-RULES.md` - mandatory rules for every change (small steps, build+test each step, SOLID, test style).
- `docs/DECISIONS.md` - decisions made with the product owner and the reasons.
- `docs/COMPONENT-ANATOMY.md` - what a component is made of, learned from 5 reference components.

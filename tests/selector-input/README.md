# Collection transition input regressions

Run from the repository root with .NET SDK 11:

```sh
dotnet run --project tests/selector-input/SelectorInputTests.csproj
```

This compiles the production `SelectionGate` and verifies release-before-rearm
for select, return, exit and mixed held-button transitions. It reproduces the
menu's exit edge detection after an in-game Escape quit and checks that only a
new Escape press can exit the collection. This is deterministic input-state
coverage, not physical keyboard, controller, desktop rendering or XR validation.
`tools/check_collection.py` presses the same buttons in a built collection.

# Material Selection Properties (Local U60 Fix)

Local fix for Steam Workshop mod `2600818338` (*Material Selection Properties* by mesi) for Oxygen Not Included build `U60-766861+`.

## What Was Fixed
1. Retargeted the Harmony postfix from `GameUtil.GetSignificantMaterialPropertyDescriptors` to `GameUtil.CollectSignificantMaterialPropertyDescriptors(Element element, List<Descriptor> results)`.
2. Recompiled against U60's `Descriptor.IncreaseIndent(int amount = 1)` signature.
3. Added defensive null guards on `___activeRecipe`, `buildingDef`, `element`, and `results`.

## Build & Deploy

```bash
dotnet build -c Release
mkdir -p "$HOME/Library/Application Support/unity.Klei.Oxygen Not Included/mods/Local/MaterialSelectionProperties"
cp bin/Release/MaterialSelectionProperties.dll mod.yaml mod_info.yaml \
  "$HOME/Library/Application Support/unity.Klei.Oxygen Not Included/mods/Local/MaterialSelectionProperties/"
```

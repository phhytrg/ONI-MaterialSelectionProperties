using System.Collections.Generic;
using HarmonyLib;
using KMod;
using STRINGS;
using UnityEngine;

namespace MaterialSelectionProperties
{
    public class MaterialSelectionProperties : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
        }
    }

    public class Options
    {
        public static bool UseStrength = false;
    }

    public class Globals
    {
        public static bool DisplayRAF = false;
        public static bool DisplayStrength = false;
    }

    [HarmonyPatch(typeof(MaterialSelector), "SetEffects")]
    public class EnableTileMaterialInfo
    {
        public static void Prefix(Recipe ___activeRecipe)
        {
            if (___activeRecipe == null)
                return;

            BuildingDef buildingDef = ___activeRecipe.GetBuildingDef();
            if (buildingDef == null || buildingDef.BuildingComplete == null)
                return;

            GameObject buildingComplete = buildingDef.BuildingComplete;
            bool isTileOrFoundation = false;

            SimCellOccupier simCellOccupier = buildingComplete.GetComponent<SimCellOccupier>();
            if (simCellOccupier != null && simCellOccupier.doReplaceElement)
                isTileOrFoundation = true;

            MakeBaseSolid.Def makeBaseSolidDef = buildingComplete.GetDef<MakeBaseSolid.Def>();
            if (makeBaseSolidDef != null && makeBaseSolidDef.occupyFoundationLayer)
                isTileOrFoundation = true;

            Door door = buildingComplete.GetComponent<Door>();
            if (door != null && buildingDef.IsFoundation)
                isTileOrFoundation = true;

            if (isTileOrFoundation)
            {
                Globals.DisplayRAF = true;
                if (Options.UseStrength)
                    Globals.DisplayStrength = true;
            }
        }

        public static void Postfix()
        {
            Globals.DisplayRAF = false;
            Globals.DisplayStrength = false;
        }
    }

    [HarmonyPatch(typeof(GameUtil), nameof(GameUtil.CollectSignificantMaterialPropertyDescriptors))]
    public class MaterialPropertyInformationPatch
    {
        public static LocString StrengthText = "Material Strength: {0}";
        public static LocString StrengthTip = "Materials with low strength are more easily broken by liquid pressure.";

        public static void Postfix(Element element, List<Descriptor> results)
        {
            if (element == null || results == null)
                return;

            string temperatureUnitSuffix = GameUtil.GetTemperatureUnitSuffix();

            float thermalConductivity = element.thermalConductivity;
            string tcText = string.Format(
                UI.ELEMENTAL.THERMALCONDUCTIVITY.NAME,
                GameUtil.GetDisplayThermalConductivity(thermalConductivity).ToString("0.000"));
            string tcTooltip = ((string)UI.ELEMENTAL.THERMALCONDUCTIVITY.TOOLTIP)
                .Replace("{THERMAL_CONDUCTIVITY}", tcText + GameUtil.GetThermalConductivitySuffix())
                .Replace("{TEMPERATURE_UNIT}", temperatureUnitSuffix);
            Descriptor tcDescriptor = default(Descriptor);
            tcDescriptor.SetupDescriptor(tcText, tcTooltip, Descriptor.DescriptorType.Effect);
            tcDescriptor.IncreaseIndent(1);
            results.Add(tcDescriptor);

            float specificHeatCapacity = element.specificHeatCapacity;
            string shcText = string.Format(
                UI.ELEMENTAL.SHC.NAME,
                GameUtil.GetDisplaySHC(specificHeatCapacity).ToString("0.000"));
            string shcTooltip = ((string)UI.ELEMENTAL.SHC.TOOLTIP)
                .Replace("{SPECIFIC_HEAT_CAPACITY}", shcText + GameUtil.GetSHCSuffix())
                .Replace("{TEMPERATURE_UNIT}", temperatureUnitSuffix);
            Descriptor shcDescriptor = default(Descriptor);
            shcDescriptor.SetupDescriptor(shcText, shcTooltip, Descriptor.DescriptorType.Effect);
            shcDescriptor.IncreaseIndent(1);
            results.Add(shcDescriptor);

            if (element.IsSolid)
            {
                string formattedMeltingPoint = GameUtil.GetFormattedTemperature(
                    element.highTemp,
                    GameUtil.TimeSlice.None,
                    GameUtil.TemperatureInterpretation.Absolute,
                    true,
                    false);
                Descriptor mpDescriptor = default(Descriptor);
                mpDescriptor.SetupDescriptor(
                    string.Format(UI.ELEMENTAL.MELTINGPOINT.NAME, formattedMeltingPoint),
                    string.Format(UI.ELEMENTAL.MELTINGPOINT.TOOLTIP, formattedMeltingPoint),
                    Descriptor.DescriptorType.Effect);
                mpDescriptor.IncreaseIndent(1);
                results.Add(mpDescriptor);
            }

            if (DlcManager.FeatureRadiationEnabled() && Globals.DisplayRAF)
            {
                string[] radLines = ELEMENTS.RADIATIONPROPERTIES.text.Split('\n');

                string rafPercent = GameUtil.GetFormattedPercent(
                    GameUtil.GetRadiationAbsorptionPercentage(element, 0f, true) * 100f,
                    GameUtil.TimeSlice.None);
                Descriptor rafDescriptor = default(Descriptor);
                rafDescriptor.SetupDescriptor(
                    string.Format(UI.DETAILTABS.DETAILS.RADIATIONABSORPTIONFACTOR.NAME, rafPercent),
                    string.Format(UI.DETAILTABS.DETAILS.RADIATIONABSORPTIONFACTOR.TOOLTIP, rafPercent),
                    Descriptor.DescriptorType.Effect);
                rafDescriptor.IncreaseIndent(1);
                results.Add(rafDescriptor);

                if (element.radiationPer1000Mass > 0f && radLines.Length > 1)
                {
                    string radFormat = radLines[1].Replace("{1}", "{0}");
                    Descriptor radEmitDescriptor = default(Descriptor);
                    radEmitDescriptor.SetupDescriptor(
                        string.Format(
                            radFormat,
                            GameUtil.GetFormattedRads(element.radiationPer1000Mass * 1.1f / 600f, GameUtil.TimeSlice.PerCycle)),
                        "",
                        Descriptor.DescriptorType.Effect);
                    radEmitDescriptor.IncreaseIndent(1);
                    results.Add(radEmitDescriptor);
                }
            }

            if (Globals.DisplayStrength)
            {
                Descriptor strengthDescriptor = default(Descriptor);
                strengthDescriptor.SetupDescriptor(
                    string.Format(StrengthText, element.strength.ToString("0.0")),
                    StrengthTip,
                    Descriptor.DescriptorType.Effect);
                strengthDescriptor.IncreaseIndent(1);
                results.Add(strengthDescriptor);
            }
        }
    }
}

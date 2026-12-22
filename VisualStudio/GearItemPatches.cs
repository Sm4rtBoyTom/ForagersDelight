using Il2CppTLD.IntBackedUnit;

namespace ForagersDelightMod
{
    internal class GearItemPatches
    {
        [HarmonyPatch(typeof(GearItem), nameof(GearItem.Awake))]
        public class Satchel
        {
            public static void Postfix(ref GearItem __instance)
            {
                if (__instance == null) return;
                
                CarryingCapacityBuff Carrybuff = __instance.GetComponent<CarryingCapacityBuff>();
                   if (Carrybuff == null) return;
                    string name = Carrybuff.name;
                    
                    if (name.Contains("GEAR_MooseHideBag") 
                        || name.Contains("MooseBagPlusScabbard")
                        || name.Contains("GEAR_SatchelM")
                        || name.Contains("GEAR_DeerSling2")
                        || name.Contains("GEAR_RabbitPocket")
                        || name.Contains("GEAR_CougarBackpack"))
                    {
                        GameManager.DestroyImmediate(Carrybuff);
                    }
                    
                WeightReductionBuff weightbuff = __instance.GetComponent<WeightReductionBuff>();
                    if (weightbuff == null) return;
                    
                    if (name.Contains("RifleScabbardA") || name.Contains("MooseBagPlusScabbard"))
                    {
                        weightbuff.m_WeightReduction = Settings.instance.RifleScabbardWeightReduction;
                    }
                    if (name.Contains("Toolbelt") || name.Contains("ToolBelt"))
                    {
                        weightbuff.m_WeightReduction = Settings.instance.ToolbeltWeightReduction;
                        weightbuff.m_AffectedItems = Settings.instance.ToolbeltItemAmount;
                    }
            }
        }

        //-----------------------Carry Capacity Shenanigans-----------------------//

        private static ItemWeight GetCarryCapacityMode()
        {
            switch (Settings.instance.CarryCapactiyMode)
            {
                case 0:
                default:
                    return ItemWeight.FromKilograms(0);
                case 1:
                    return ItemWeight.FromKilograms(2.5f);
                case 2:
                    return ItemWeight.FromKilograms(5f);
                case 3:
                    return ItemWeight.FromKilograms(7.5f);
                case 4:
                    return ItemWeight.FromKilograms(10f);
            }
        }

        private static void ApplyCarryCapacityMode(ref ItemWeight result)
        {
            ItemWeight lower = GetCarryCapacityMode();
            if (lower <= ItemWeight.FromKilograms(0)) return;

            result = ItemWeight.Max(result - lower, ItemWeight.FromKilograms(0));
        }

        [HarmonyPatch(typeof(Encumber), nameof(Encumber.GetMaxCarryCapacityKG))]
        internal static class MaxCarryCapacityPatch
        {
            public static void Postfix(ref ItemWeight __result)
            {
                ApplyCarryCapacityMode(ref __result);
            }
        }

        [HarmonyPatch(typeof(Encumber), nameof(Encumber.GetMaxCarryCapacityWhenExhaustedKG))]
        internal static class MaxCarryCapacityWhenExhaustedPatch
        {
            private static void Postfix(ref ItemWeight __result)
            {
                ApplyCarryCapacityMode(ref __result);
            }
        }

        [HarmonyPatch(typeof(Encumber), nameof(Encumber.GetNoSprintCarryCapacityKG))]
        internal static class NoSprintCarryCapacityPatch
        {
            private static void Postfix(ref ItemWeight __result)
            {
                ApplyCarryCapacityMode(ref __result);
            }
        }

        [HarmonyPatch(typeof(Encumber), nameof(Encumber.GetNoWalkCarryCapacityKG))]
        internal static class NoWalkCarryCapacityPatch
        {
            private static void Postfix(ref ItemWeight __result)
            {
                ApplyCarryCapacityMode(ref __result);
            }
        }

        [HarmonyPatch(typeof(Encumber), nameof(Encumber.GetEncumberLowThresholdKG))]
        internal static class EncumberLowThresholdPatch
        {
            private static void Postfix(ref ItemWeight __result)
            {
                ApplyCarryCapacityMode(ref __result);
            }
        }

        [HarmonyPatch(typeof(Encumber), nameof(Encumber.GetEncumberMedThresholdKG))]
        internal static class EncumberMedThresholdPatch
        {
            private static void Postfix(ref ItemWeight __result)
            {
                ApplyCarryCapacityMode(ref __result);
            }
        }

        [HarmonyPatch(typeof(Encumber), nameof(Encumber.GetEncumberHighThresholdKG))]
        internal static class EncumberHighThresholdPatch
        {
            private static void Postfix(ref ItemWeight __result)
            {
                ApplyCarryCapacityMode(ref __result);
            }
        }
    }
}

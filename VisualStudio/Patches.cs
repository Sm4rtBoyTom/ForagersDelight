using Il2CppTLD.IntBackedUnit;

namespace ForagersDelightMod
{
    internal class CarryCapacityBuffManager
    {
        [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.GetCarryCapacityKGBuff))]
        public class ApplyCarryCapacityBuff
        {
            // The bonus only depends on what is worn and on the settings, so it is worked out once
            // and reused until the outfit or a setting changes (this runs several times a frame).
            private static readonly ClothingLayer[] legLayers = { ClothingLayer.Top, ClothingLayer.Top2 };
            private static readonly ClothingLayer[] bodylayers = { ClothingLayer.Mid, ClothingLayer.Base, ClothingLayer.Top, ClothingLayer.Top2 };

            private static readonly int[] wornLegs = new int[2];
            private static readonly int[] wornBody = new int[4];
            private static readonly int[] wornAccessory = new int[4];

            private static ItemWeight cachedBonus = ItemWeight.Zero;
            private static bool settingsChanged = true;

            internal static void RefreshBonus() => settingsChanged = true;

            public static void Postfix(PlayerManager __instance, ref ItemWeight __result)
            {
                bool changed = settingsChanged;
                changed |= UpdateWorn(__instance, ClothingRegion.Legs, legLayers, wornLegs);
                changed |= UpdateWorn(__instance, ClothingRegion.Chest, bodylayers, wornBody);
                changed |= UpdateWorn(__instance, ClothingRegion.Accessory, bodylayers, wornAccessory);

                if (!changed)
                {
                    __result += cachedBonus;
                    return;
                }

                ItemWeight before = __result;
                AddBonuses(__instance, ref __result);
                cachedBonus = __result - before;
                settingsChanged = false;
            }

            // Remembers the instance id of each worn item, 0 for an empty slot
            private static bool UpdateWorn(PlayerManager manager, ClothingRegion region, ClothingLayer[] layers, int[] worn)
            {
                bool changed = false;

                for (int i = 0; i < layers.Length; i++)
                {
                    GearItem clothing = manager.GetClothingInSlot(region, layers[i]);
                    int id = clothing == null ? 0 : clothing.GetInstanceID();

                    if (worn[i] != id)
                    {
                        worn[i] = id;
                        changed = true;
                    }
                }

                return changed;
            }

            private static void AddBonuses(PlayerManager __instance, ref ItemWeight __result)
            {

                foreach (ClothingLayer layer in legLayers)
                {
                    GearItem clothing = __instance.GetClothingInSlot(ClothingRegion.Legs, layer);
                    if (clothing == null) continue;
                    string name = clothing.name;

                    if (name.Contains("Cargo"))
                        __result += ItemWeight.FromKilograms(Settings.instance.CargoPantsBonus /2);

                        if (name.Contains("Combat"))
                        __result += ItemWeight.FromKilograms(Settings.instance.CombatPantsBonus /2);

                        if (name == "GEAR_DeerSkinPants")
                        __result += ItemWeight.FromKilograms(Settings.instance.DeerSkinBonus /2);

                            if (name == "GEAR_DeerskinToolbelt")
                            __result += ItemWeight.FromKilograms(Settings.instance.DeerSkinBonus /2);

                    if (name.Contains("GEAR_Jeans"))
                        __result += ItemWeight.FromKilograms(Settings.instance.JeansBuff /2);

                        if (name == "GEAR_MinersPants")
                        __result += ItemWeight.FromKilograms(Settings.instance.MinersPantsBuff /2);

                            if (name == "GEAR_MinerToolbelt")
                            __result += ItemWeight.FromKilograms(Settings.instance.MinersPantsBuff /2);

                    if (name == "GEAR_InsulatedPants")
                        __result += ItemWeight.FromKilograms(Settings.instance.SnowPantsBuff / 2);

                            if (name == "GEAR_InsulatedToolbelt")
                            __result += ItemWeight.FromKilograms(Settings.instance.SnowPantsBuff / 2);

                    if (name == "GEAR_WorkPants")
                        __result += ItemWeight.FromKilograms(Settings.instance.WorkPantsBuff /2);

                            if (name == "GEAR_WorkToolbelt")
                            __result += ItemWeight.FromKilograms(Settings.instance.WorkPantsBuff /2);
                }
                foreach (ClothingLayer layer in bodylayers)
                {
                    GearItem clothing = __instance.GetClothingInSlot(ClothingRegion.Chest, layer);
                    if (clothing == null) continue;
                    string name = clothing.name;

                    if (name == "GEAR_DeerskinCoat_MOD")
                        __result += ItemWeight.FromKilograms(Settings.instance.DeerskinCoat / 2);

                    //NorthFolk Clothing Pack above

                    if (name == "GEAR_BearSkinCoat")
                        __result += ItemWeight.FromKilograms(Settings.instance.Bearskinbouns /2);

                    if (name == "GEAR_CowichanSweater")
                        __result += ItemWeight.FromKilograms(Settings.instance.CowichanBonus /2);

                    if (name == "GEAR_DownVest")
                        __result += ItemWeight.FromKilograms(Settings.instance.DownVestBonus /2);

                    if (name == "GEAR_CottonShirt")
                        __result += ItemWeight.FromKilograms(Settings.instance.DressShirtBonus /2);

                    if (name == "GEAR_PremiumWinterCoat")
                        __result += ItemWeight.FromKilograms(Settings.instance.ExParkaBonus /2);

                    if (name == "GEAR_SweaterChristmasA")
                        __result += ItemWeight.FromKilograms(Settings.instance.christmasSweaterBonus /2);

                    if (name == "GEAR_FishermanSweater")
                        __result += ItemWeight.FromKilograms(Settings.instance.FisherManSweaterBonus /2);

                    if (name == "GEAR_JacketLeatherFlightA")
                        __result += ItemWeight.FromKilograms(Settings.instance.FlightJacketBonus /2);

                    if (name == "GEAR_JerseyHockeyA")
                        __result += ItemWeight.FromKilograms(Settings.instance.HockeyBonus /2);

                    if (name == "GEAR_CottonHoodie")
                        __result += ItemWeight.FromKilograms(Settings.instance.HoodieBonus /2);

                    if (name == "GEAR_SkiJacket")
                        __result += ItemWeight.FromKilograms(Settings.instance.SkiJacketbonus /2);

                    if (name == "GEAR_MackinawJacket")
                        __result += ItemWeight.FromKilograms(Settings.instance.MackinawBonus /2);

                    if (name == "GEAR_QualityWinterCoat")
                        __result += ItemWeight.FromKilograms(Settings.instance.QualWinterCoatBonus /2);

                    if (name == "GEAR_MilitaryParka")
                        __result += ItemWeight.FromKilograms(Settings.instance.MilitaryParkaBonus /2);

                    if (name == "GEAR_MilitaryParka")
                        __result += ItemWeight.FromKilograms(Settings.instance.MilitaryParkaBonus /2);

                    if (name == "GEAR_MinersJacket")
                        __result += ItemWeight.FromKilograms(Settings.instance.MinerJacketBonus /2);

                    if (name == "GEAR_MooseHideCloak")
                        __result += ItemWeight.FromKilograms(Settings.instance.MooseCoatbonus /2);

                    if (name == "GEAR_HeavyParka")
                        __result += ItemWeight.FromKilograms(Settings.instance.HeavyParkaBonus /2);

                    if (name == "GEAR_PlaidShirt")
                        __result += ItemWeight.FromKilograms(Settings.instance.ShirtSquareBonus /2);

                    if (name == "GEAR_LightParka")
                        __result += ItemWeight.FromKilograms(Settings.instance.LightParkaBonus /2);

                    if (name == "GEAR_DownSkiJacket")
                        __result += ItemWeight.FromKilograms(Settings.instance.DownSkiJacketBonus /2);

                    if (name == "GEAR_InsulatedVest")
                        __result += ItemWeight.FromKilograms(Settings.instance.SportVestBonus /2);

                    if (name == "GEAR_FleeceSweater")
                        __result += ItemWeight.FromKilograms(Settings.instance.Sweatshirtbonus /2);

                    if (name == "GEAR_TacticalJacket")
                        __result += ItemWeight.FromKilograms(Settings.instance.TacticalJacketBonus /2);

                    if (name == "GEAR_HeavyWoolSweater")
                        __result += ItemWeight.FromKilograms(Settings.instance.HeavyWoolSweaterBonus /2);

                    if (name == "GEAR_WoolSweater")
                        __result += ItemWeight.FromKilograms(Settings.instance.WoolSweaterBonus /2);

                    //T-Shirts
                    if (name == "GEAR_TeeShirt")
                        __result += ItemWeight.FromKilograms(Settings.instance.TshirtBonus /2);

                    if (name.Contains("TShirt"))
                        __result += ItemWeight.FromKilograms(Settings.instance.TshirtBonus /2);

                    if (name == "GEAR_DownParka")
                        __result += ItemWeight.FromKilograms(Settings.instance.DownParkaBonus /2);

                    if (name == "GEAR_BasicWinterCoat")
                        __result += ItemWeight.FromKilograms(Settings.instance.BasicWinterCoatbonus /2);

                    if (name == "GEAR_WolfSkinCape")
                        __result += ItemWeight.FromKilograms(Settings.instance.WolfSkinBonus /2);

                    if (name == "GEAR_WoolShirt")
                        __result += ItemWeight.FromKilograms(Settings.instance.WoolShirtBonus /2);
                }
                foreach (ClothingLayer layer in bodylayers)
                {
                    GearItem clothing = __instance.GetClothingInSlot(ClothingRegion.Accessory, layer);
                    if (clothing == null) continue;
                    string name = clothing.name;

                    if (name == "GEAR_MooseHideBag")
                        __result += ItemWeight.FromKilograms(Settings.instance.MooseSatchel);

                    if (name == "GEAR_MooseBagPlusScabbard")
                        __result += ItemWeight.FromKilograms(Settings.instance.MooseSatchel);

                    //Camping Tools
                    if (name == "GEAR_SatchelM")
                        __result += ItemWeight.FromKilograms(Settings.instance.SatchelM);

                       //Nomad's Expedition
                    if (name == "GEAR_DeerSling2")
                        __result += ItemWeight.FromKilograms(Settings.instance.DeerSling);

                    if (name == "GEAR_RabbitPocket")
                        __result += ItemWeight.FromKilograms(Settings.instance.RabbitPocket);
                       //Cougar Backpack
                    if (name == "GEAR_CougarBackpack")
                        __result += ItemWeight.FromKilograms(Settings.instance.CougarBackpack);
                }
        }
    }
}
}

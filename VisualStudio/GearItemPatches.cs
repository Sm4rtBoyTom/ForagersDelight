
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

                        if (__instance.name.Contains("RifleScabbardA") || __instance.name.Contains("MooseBagPlusScabbard"))
                        {
                            weightbuff.m_WeightReduction = Settings.instance.RifleScabbardWeightReduction;
                        }
                        if (__instance.name.Contains("Toolbelt") || __instance.name.Contains("ToolBelt"))
                        {
                            weightbuff.m_WeightReduction = Settings.instance.ToolbeltWeightReduction;
                            weightbuff.m_AffectedItems = Settings.instance.ToolbeltItemAmount;
                        }
            }
        }
    }
}
namespace ForagersDelightMod
{
    internal class Settings : JsonModSettings
    {
        internal static Settings instance = new Settings();

        [Section("Balancing")]

        [Name("Max Carry Weight Capacity")]
        [Description("Decreases player's default carry weight - for balancing purposes. Default - (Vanilla) 30 kg")]
        [Choice("Vanilla", "Voyager", "Stalker", "Interloper", "Misery")]
        public int CarryCapactiyMode = 4;

        [Section("Accessories")]

        [Name("Show")]
        [Description("Accessories Category")]
        public bool AccessoriesCategory = false;

        [Name("Cougar Backpack")]
        [Description("Carry Weight Bonus in kilograms. Default - 10 kg")]
        [Slider(5f, 15f, 111)]
        public float CougarBackpack = 10f;

        [Name("Deer Sling")]
        [Description("Carry Weight Bonus in kilograms. Default - 2.3 kg")]
        [Slider(2.3f, 4f, 18)]
        public float DeerSling = 2.3f;

        [Name("Moose-Hide Satchel")]
        [Description("Carry Weight Bonus in kilograms. Default - 5 kg")]
        [Slider(5f, 10f, 51)]
        public float MooseSatchel = 5f;

        [Name("Rabbit Bag")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.6 kg")]
        [Slider(0.6f, 2.5f, 20)]
        public float RabbitPocket = 0.6f;

        [Name("Ranger Satchel")]
        [Description("Carry Weight Bonus in kilograms. Default - 2 Kg")]
        [Slider(2f, 5f, 31)]
        public float SatchelM = 2f;

        [Name("Rifle Holster")]
        [Description("Weight Reduction of Rifles When Rifle Holster is Equipped. Default - 50 % [Requires scene reload]")]
        [Slider(0.1f, 0.9f, 9)]
        public float RifleScabbardWeightReduction = 0.5f;

        [Name("Tool Belt")]
        [Description("Weight Reduction of Tools When Tool Belt is Equipped. Default - 50 % [Requires scene reload]")]
        [Slider(0.1f, 0.9f, 9)]
        public float ToolbeltWeightReduction = 0.5f;

        [Name("Tool Belt - `Tool slots`")]
        [Description("Number of Tools With Reduced Weight When Tool Belt is Equipped. Default - 3 slots [Requires scene reload]")]
        [Slider(2, 5, 4)]
        public int ToolbeltItemAmount = 3;

        [Section("Lower Body")]

        [Name("Show")]
        [Description("Lower Body Clothing Category")]
        public bool LowerBodyCategory = false;

        [Name("Cargo Pants")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.5 kg.")]
        [Slider(0f, 2f, 21)]
        public float CargoPantsBonus = 1f;

        [Name("Combat Pants")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.5 kg")]
        [Slider(0f, 2f, 21)]
        public float CombatPantsBonus = 1f;

        [Name("Deerskin Pants")]
        [Description("Carry Weight Bonus in kilograms. Default - 0 kg")]
        [Slider(0f, 2f, 21)]
        public float DeerSkinBonus = 0f;

        [Name("Jeans")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.3 kg")]
        [Slider(0f, 2f, 21)]
        public float JeansBuff = 0.6f;

        [Name("Miner's Pants")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.3 kg")]
        [Slider(0f, 2f, 21)]
        public float MinersPantsBuff = 0.6f;

        [Name("Snow Pants")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.3 kg")]
        [Slider(0f, 2f, 21)]
        public float SnowPantsBuff = 0.6f;

        [Name("Wolfskin Pants")]
        [Description("Carry Weight Bonus in KG. Default - 0 kg")]
        [Slider(0f, 2f, 21)]
        public float WolfSkinBuff = 0f;

        [Name("Work Pants")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.3 kg")]
        [Slider(0f, 2f, 21)]
        public float WorkPantsBuff = 0.6f;

        [Section("Outer Upper Body")]

        [Name("Show")]
        [Description("Outer Upper Body Clothing Category")]
        public bool OuterUpperBodyCategory = false;

        [Name("Bearskin Coat")]
        [Description("Carry Weight Bonus in kilograms. Default - 0 kg.")]
        [Slider(0f, 2f, 21)]
        public float Bearskinbouns = 0f;

        [Name("Deerskin Coat")]
        [Description("Carry Weight Bonus in kilograms. Default - 0 kg")]
        [Slider(0f, 2f, 21)]
        public float DeerskinCoat = 0f;

        [Name("Down Vest")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.2 kg.")]
        [Slider(0f, 2f, 21)]
        public float DownVestBonus = 0.4f;

        [Name("Expedition Parka")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.25 kg.")]
        [Slider(0f, 2f, 21)]
        public float ExParkaBonus = 0.5f;

        [Name("Flight Jacket")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.4 kg.")]
        [Slider(0f, 2f, 21)]
        public float FlightJacketBonus = 0.8f;

        [Name("Light Shell")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.2 kg.")]
        [Slider(0f, 2f, 21)]
        public float SkiJacketbonus = 0.4f;

        [Name("Mackinaw Jacket")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.3 kg.")]
        [Slider(0f, 2f, 21)]
        public float MackinawBonus = 0.6f;

        [Name("Mariner's Pea Coat")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.2 kg.")]
        [Slider(0f, 2f, 21)]
        public float QualWinterCoatBonus = 0.4f;

        [Name("Military Coat")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.3 kg.")]
        [Slider(0f, 2f, 21)]
        public float MilitaryParkaBonus = 0.6f;

        [Name("Miner's Jacket")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.25 kg.")]
        [Slider(0f, 2f, 21)]
        public float MinerJacketBonus = 0.5f;

        [Name("Moose-Hide Cloak")]
        [Description("Carry Weight Bonus in kilograms. Default - 0 kg.")]
        [Slider(0f, 2f, 21)]
        public float MooseCoatbonus = 0f;

        [Name("Old Fashioned Parka")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.2 kg.")]
        [Slider(0f, 2f, 21)]
        public float HeavyParkaBonus = 0.4f;

        [Name("Simple Parka")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.25 kg.")]
        [Slider(0f, 2f, 21)]
        public float LightParkaBonus = 0.5f;

        [Name("Ski Jacket")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.3 kg.")]
        [Slider(0f, 2f, 21)]
        public float DownSkiJacketBonus = 0.6f;

        [Name("Sport Vest")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.1 kg.")]
        [Slider(0f, 2f, 21)]
        public float SportVestBonus = 0.2f;

        [Name("Tactical jacket")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.4 kg.")]
        [Slider(0f, 2f, 21)]
        public float TacticalJacketBonus = 0.8f;

        [Name("Urban Parka")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.2 kg.")]
        [Slider(0f, 2f, 21)]
        public float DownParkaBonus = 0.4f;

        [Name("Whaler's Coat")]
        [Description("Carry Weight Bonus in kilograms. Default - 0 kg.")]
        [Slider(0f, 2f, 21)]
        public float WhalersCoatBonus = 0f;

        [Name("Windbreaker")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.2 kg.")]
        [Slider(0f, 2f, 21)]
        public float BasicWinterCoatbonus = 0.4f;

        [Name("Wolfskin Coat")]
        [Description("Carry Weight Bonus in kilograms. Default - 0 kg.")]
        [Slider(0f, 2f, 21)]
        public float WolfSkinBonus = 0f;

        [Section("Inner Upper Body")]

        [Name("Show")]
        [Description("Outer Upper Body Clothing Category")]
        public bool InnerUpperBodyCategory = false;

        [Name("Cowichan Sweater")]
        [Description("Carry Weight Bonus in kilograms. Default - 0 kg.")]
        [Slider(0f, 2f, 21)]
        public float CowichanBonus = 0f;

        [Name("Dress Shirt")]
        [Description("Carry Weight Bonus in kilograms. Default - 0 kg.")]
        [Slider(0f, 2f, 21)]
        public float DressShirtBonus = 0f;

        [Name("Festive Sweater")]
        [Description("Carry Weight Bonus in kilograms. Default - 0 kg.")]
        [Slider(0f, 2f, 21)]
        public float christmasSweaterBonus = 0f;

        [Name("Fisherman's Sweater")]
        [Description("Carry Weight Bonus in kilograms. Default - 0 kg.")]
        [Slider(0f, 2f, 21)]
        public float FisherManSweaterBonus = 0f;

        [Name("Hockey jersey")]
        [Description("Carry Weight Bonus in kilograms. Default - 0 kg.")]
        [Slider(0f, 2f, 21)]
        public float HockeyBonus = 0f;

        [Name("Hoodie")]
        [Description("Carry Weight Bonus in kilograms. Default - 0 kg.")]
        [Slider(0f, 2f, 21)]
        public float HoodieBonus = 0f;

        [Name("Islander sweater")]
        [Description("Carry Weight Bonus in kilograms. Default - 0 kg.")]
        [Slider(0f, 2f, 21)]
        public float IslanderSweater = 0f;

        [Name("Plaid Shirt")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.05 kg.")]
        [Slider(0f, 2f, 21)]
        public float ShirtSquareBonus = 0.1f;

        [Name("Sweatshirt")]
        [Description("Carry Weight Bonus in kilograms. Default - 0 kg.")]
        [Slider(0f, 2f, 21)]
        public float Sweatshirtbonus = 0f;

        [Name("Thick Wool Sweater")]
        [Description("Carry Weight Bonus in kilograms. Default - 0 kg.")]
        [Slider(0f, 2f, 21)]
        public float HeavyWoolSweaterBonus = 0f;

        [Name("Thin Wool Sweater")]
        [Description("Carry Weight Bonus in kilograms. Default - 0 kg.")]
        [Slider(0f, 2f, 21)]
        public float WoolSweaterBonus = 0f;

        [Name("T-Shirt")]
        [Description("Carry Weight Bonus in kilograms. Default - 0 kg.")]
        [Slider(0f, 2f, 21)]
        public float TshirtBonus = 0f;

        [Name("Wool Shirt")]
        [Description("Carry Weight Bonus in kilograms. Default - 0.05 kg.")]
        [Slider(0f, 2f, 21)]
        public float WoolShirtBonus = 0.1f;

        [Section("Reset Settings")]
        [Name("Reset To Default")]
        [Description("Resets all settings to Default. [Requires scene reload]")]
        public bool ResetSettings = false;

        protected override void OnChange(FieldInfo field, object? oldValue, object? newValue)
        {
            CarryCapacityBuffManager.ApplyCarryCapacityBuff.RefreshBonus();
            RefreshFields();
        }

        protected override void OnConfirm()
        {
            ApplyReset();
            base.OnConfirm();
            CarryCapacityBuffManager.ApplyCarryCapacityBuff.RefreshBonus();
            instance.ResetSettings = false;
            RefreshGUI();
        }
        public static void ApplyReset()
        {
            if (instance.ResetSettings == true)
            {
                 // Lower Body Section
                instance.CargoPantsBonus = 1f;
                instance.CombatPantsBonus = 1f;
                instance.JeansBuff = 0.6f;
                instance.MinersPantsBuff = 0.6f;
                instance.WorkPantsBuff = 0.6f;
                instance.SnowPantsBuff = 0.6f;
                instance.WolfSkinBuff = 0f;
                instance.DeerSkinBonus = 0f;
                 // Outer Upper Body Section
                instance.Bearskinbouns = 0f;
                instance.DownVestBonus = 0.4f;
                instance.ExParkaBonus = 0.5f;
                instance.FlightJacketBonus = 0.4f;
                instance.SkiJacketbonus = 0.4f;
                instance.MackinawBonus = 0.6f;
                instance.QualWinterCoatBonus = 0.4f;
                instance.MilitaryParkaBonus = 0.6f;
                instance.MinerJacketBonus = 0.5f;
                instance.MooseCoatbonus = 0f;
                instance.HeavyParkaBonus = 0.4f;
                instance.LightParkaBonus = 0.5f;
                instance.DownSkiJacketBonus = 0.6f;
                instance.SportVestBonus = 0.2f;
                instance.TacticalJacketBonus = 0.8f;
                instance.DownParkaBonus = 0.4f;
                instance.BasicWinterCoatbonus = 0.4f;
                instance.WolfSkinBonus = 0f;
                instance.WhalersCoatBonus = 0f;
                // Inner Upper Body Section
                instance.CowichanBonus = 0f;
                instance.DressShirtBonus = 0f;
                instance.christmasSweaterBonus = 0f;
                instance.FisherManSweaterBonus = 0f;
                instance.HockeyBonus = 0f;
                instance.HoodieBonus = 0f;
                instance.ShirtSquareBonus = 0.1f;
                instance.Sweatshirtbonus = 0f;
                instance.HeavyWoolSweaterBonus = 0f;
                instance.WoolSweaterBonus = 0f;
                instance.TshirtBonus = 0f;
                instance.WoolShirtBonus = 0.1f;
                instance.IslanderSweater = 0f;
                // Accessories + Mod Compatibility
                instance.MooseSatchel = 5f;
                instance.SatchelM = 2f;
                instance.DeerSling = 2.3f;
                instance.RabbitPocket = 0.6f;
                instance.CougarBackpack = 10f;
                instance.DeerskinCoat = 0f;

                instance.RifleScabbardWeightReduction = 0.5f;
                instance.ToolbeltWeightReduction = 0.5f;
                instance.ToolbeltItemAmount = 3;

                instance.AccessoriesCategory = false;
                instance.LowerBodyCategory = false;
                instance.OuterUpperBodyCategory = false;
                instance.InnerUpperBodyCategory = false;

                instance.CarryCapactiyMode = 0;
            }
        }

        internal static void OnLoad()
        {
            instance.RefreshFields();
        }

        internal void RefreshFields()
        {
            // Accessory Visibility Checks
            if (instance.AccessoriesCategory == true)
            {
                SetFieldVisible(nameof(instance.CougarBackpack), true);
                SetFieldVisible(nameof(instance.MooseSatchel), true);
                SetFieldVisible(nameof(instance.SatchelM), true);
                SetFieldVisible(nameof(instance.DeerSling), true);
                SetFieldVisible(nameof(instance.RabbitPocket), true);
                SetFieldVisible(nameof(instance.RifleScabbardWeightReduction), true);
                SetFieldVisible(nameof(instance.ToolbeltWeightReduction), true);
                SetFieldVisible(nameof(instance.ToolbeltItemAmount), true);
            }
            else
            {
                SetFieldVisible(nameof(instance.CougarBackpack), false);
                SetFieldVisible(nameof(instance.MooseSatchel), false);
                SetFieldVisible(nameof(instance.SatchelM), false);
                SetFieldVisible(nameof(instance.DeerSling), false);
                SetFieldVisible(nameof(instance.RabbitPocket), false);
                SetFieldVisible(nameof(instance.RifleScabbardWeightReduction), false);
                SetFieldVisible(nameof(instance.ToolbeltWeightReduction), false);
                SetFieldVisible(nameof(instance.ToolbeltItemAmount), false);
            }

            // Outer Upper Body Visibility Checks
            if (instance.OuterUpperBodyCategory == true)
            {
                SetFieldVisible(nameof(instance.Bearskinbouns), true);
                SetFieldVisible(nameof(instance.DeerskinCoat), true);
                SetFieldVisible(nameof(instance.DownVestBonus), true);
                SetFieldVisible(nameof(instance.ExParkaBonus), true);
                SetFieldVisible(nameof(instance.FlightJacketBonus), true);
                SetFieldVisible(nameof(instance.SkiJacketbonus), true);
                SetFieldVisible(nameof(instance.MackinawBonus), true);
                SetFieldVisible(nameof(instance.QualWinterCoatBonus), true);
                SetFieldVisible(nameof(instance.MilitaryParkaBonus), true);
                SetFieldVisible(nameof(instance.MinerJacketBonus), true);
                SetFieldVisible(nameof(instance.MooseCoatbonus), true);
                SetFieldVisible(nameof(instance.HeavyParkaBonus), true);
                SetFieldVisible(nameof(instance.LightParkaBonus), true);
                SetFieldVisible(nameof(instance.DownSkiJacketBonus), true);
                SetFieldVisible(nameof(instance.SportVestBonus), true);
                SetFieldVisible(nameof(instance.TacticalJacketBonus), true);
                SetFieldVisible(nameof(instance.DownParkaBonus), true);
                SetFieldVisible(nameof(instance.BasicWinterCoatbonus), true);
                SetFieldVisible(nameof(instance.WolfSkinBonus), true);
                SetFieldVisible(nameof(instance.WhalersCoatBonus), true);
            }
            else
            {
                SetFieldVisible(nameof(instance.Bearskinbouns), false);
                SetFieldVisible(nameof(instance.DeerskinCoat), false);
                SetFieldVisible(nameof(instance.DownVestBonus), false);
                SetFieldVisible(nameof(instance.ExParkaBonus), false);
                SetFieldVisible(nameof(instance.FlightJacketBonus), false);
                SetFieldVisible(nameof(instance.SkiJacketbonus), false);
                SetFieldVisible(nameof(instance.MackinawBonus), false);
                SetFieldVisible(nameof(instance.QualWinterCoatBonus), false);
                SetFieldVisible(nameof(instance.MilitaryParkaBonus), false);
                SetFieldVisible(nameof(instance.MinerJacketBonus), false);
                SetFieldVisible(nameof(instance.MooseCoatbonus), false);
                SetFieldVisible(nameof(instance.HeavyParkaBonus), false);
                SetFieldVisible(nameof(instance.LightParkaBonus), false);
                SetFieldVisible(nameof(instance.DownSkiJacketBonus), false);
                SetFieldVisible(nameof(instance.SportVestBonus), false);
                SetFieldVisible(nameof(instance.TacticalJacketBonus), false);
                SetFieldVisible(nameof(instance.DownParkaBonus), false);
                SetFieldVisible(nameof(instance.BasicWinterCoatbonus), false);
                SetFieldVisible(nameof(instance.WolfSkinBonus), false);
                SetFieldVisible(nameof(instance.WhalersCoatBonus), false);
            }
            // Inner Upper Body Visibility Checks
            if (instance.InnerUpperBodyCategory == true)
            {
                SetFieldVisible(nameof(instance.CowichanBonus), true);
                SetFieldVisible(nameof(instance.DressShirtBonus), true);
                SetFieldVisible(nameof(instance.christmasSweaterBonus), true);
                SetFieldVisible(nameof(instance.FisherManSweaterBonus), true);
                SetFieldVisible(nameof(instance.HockeyBonus), true);
                SetFieldVisible(nameof(instance.HoodieBonus), true);
                SetFieldVisible(nameof(instance.ShirtSquareBonus), true);
                SetFieldVisible(nameof(instance.Sweatshirtbonus), true);
                SetFieldVisible(nameof(instance.HeavyWoolSweaterBonus), true);
                SetFieldVisible(nameof(instance.WoolSweaterBonus), true);
                SetFieldVisible(nameof(instance.TshirtBonus), true);
                SetFieldVisible(nameof(instance.WoolShirtBonus), true);
                SetFieldVisible(nameof(instance.IslanderSweater), true);
            }
            else
            {
                SetFieldVisible(nameof(instance.CowichanBonus), false);
                SetFieldVisible(nameof(instance.DressShirtBonus), false);
                SetFieldVisible(nameof(instance.christmasSweaterBonus), false);
                SetFieldVisible(nameof(instance.FisherManSweaterBonus), false);
                SetFieldVisible(nameof(instance.HockeyBonus), false);
                SetFieldVisible(nameof(instance.HoodieBonus), false);
                SetFieldVisible(nameof(instance.ShirtSquareBonus), false);
                SetFieldVisible(nameof(instance.Sweatshirtbonus), false);
                SetFieldVisible(nameof(instance.HeavyWoolSweaterBonus), false);
                SetFieldVisible(nameof(instance.WoolSweaterBonus), false);
                SetFieldVisible(nameof(instance.TshirtBonus), false);
                SetFieldVisible(nameof(instance.WoolShirtBonus), false);
                SetFieldVisible(nameof(instance.IslanderSweater), false);
            }

            // Lower Body Visibility Checks
            if (instance.LowerBodyCategory == true)
            {
                SetFieldVisible(nameof(instance.CargoPantsBonus), true);
                SetFieldVisible(nameof(instance.CombatPantsBonus), true);
                SetFieldVisible(nameof(instance.DeerSkinBonus), true);
                SetFieldVisible(nameof(instance.JeansBuff), true);
                SetFieldVisible(nameof(instance.MinersPantsBuff), true);
                SetFieldVisible(nameof(instance.SnowPantsBuff), true);
                SetFieldVisible(nameof(instance.WolfSkinBuff), true);
                SetFieldVisible(nameof(instance.WorkPantsBuff), true);
            }
            else
            {
                SetFieldVisible(nameof(instance.CargoPantsBonus), false);
                SetFieldVisible(nameof(instance.CombatPantsBonus), false);
                SetFieldVisible(nameof(instance.DeerSkinBonus), false);
                SetFieldVisible(nameof(instance.JeansBuff), false);
                SetFieldVisible(nameof(instance.MinersPantsBuff), false);
                SetFieldVisible(nameof(instance.SnowPantsBuff), false);
                SetFieldVisible(nameof(instance.WolfSkinBuff), false);
                SetFieldVisible(nameof(instance.WorkPantsBuff), false);
            }
        }
    }
}
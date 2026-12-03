namespace BardSongTracker.Openers
{
    /// <summary>
    /// Cooldowns that come back on the 30s and 60s marks. Filler GCDs are not included.
    /// Recast buckets come from the game action sheet.
    /// </summary>
    internal static class BurstCatalog
    {
        internal readonly struct BurstButton
        {
            public BurstButton(int bucket, string name, uint icon, params uint[] ids)
            {
                Bucket = bucket;
                Name = name;
                Icon = icon;
                Ids = ids;
            }

            public int Bucket { get; }
            public string Name { get; }
            public uint Icon { get; }
            public uint[] Ids { get; }
        }

        private static readonly BurstButton[] PLD =
        {
            new(60, "Fight Or Flight", 20u, 20u),
            new(60, "Imperator", 36921u, 36921u),
            new(30, "Circle Of Scorn", 23u, 23u),
            new(30, "Expiacion", 25747u, 25747u),
            new(30, "Intervene", 16461u, 16461u),
        };

        private static readonly BurstButton[] WAR =
        {
            new(60, "Infuriate", 52u, 52u),
            new(60, "Inner Release", 7389u, 7389u),
            new(30, "Upheaval", 7387u, 7387u),
            new(30, "Onslaught", 7386u, 7386u),
        };

        private static readonly BurstButton[] DRK =
        {
            new(120, "Living Shadow", 16472u, 16472u),
            new(60, "Delirium", 7390u, 7390u),
            new(90, "Salted Earth", 3639u, 3639u),
            new(60, "Shadowbringer", 25757u, 25757u),
            new(60, "Carve And Spit", 3643u, 3643u),
        };

        private static readonly BurstButton[] GNB =
        {
            new(60, "Bloodfest", 16164u, 16164u),
            new(60, "No Mercy", 16138u, 16138u),
            new(30, "Gnashing Fang", 16146u, 16146u),
            new(60, "Double Down", 25760u, 25760u),
            new(30, "Blasting Zone", 16165u, 16165u),
            new(60, "Bow Shock", 16159u, 16159u),
        };

        private static readonly BurstButton[] WHM =
        {
            new(120, "Presence Of Mind", 136u, 136u),
            new(30, "Assize", 3571u, 3571u),
        };

        private static readonly BurstButton[] SCH =
        {
            new(60, "Aetherflow", 166u, 166u),
            new(180, "Dissipation", 3587u, 3587u),
            new(120, "Chain Stratagem", 7436u, 7436u),
        };

        private static readonly BurstButton[] AST =
        {
            new(60, "Earthly Star", 7439u, 7439u),
            new(90, "Lightspeed", 3606u, 3606u),
            new(120, "Divination", 16552u, 16552u),
            new(60, "Umbral Draw", 37018u, 37018u),
        };

        private static readonly BurstButton[] SGE =
        {
            new(30, "Phlegma 3", 24313u, 24313u),
            new(60, "Psyche", 37033u, 37033u),
        };

        private static readonly BurstButton[] MNK =
        {
            new(30, "Perfect Balance", 69u, 69u),
            new(120, "Brotherhood", 7396u, 7396u),
            new(60, "Riddle Of Fire", 7395u, 7395u),
            new(90, "Riddle Of Wind", 25766u, 25766u),
        };

        private static readonly BurstButton[] DRG =
        {
            new(60, "Lance Charge", 85u, 85u),
            new(120, "Battle Litany", 3557u, 3557u),
            new(60, "Geirskogul", 3555u, 3555u),
            new(30, "High Jump", 16478u, 16478u),
            new(30, "Life Surge", 83u, 83u),
            new(120, "Dragonfire Dive", 96u, 96u),
            new(30, "Stardiver", 16480u, 16480u),
        };

        private static readonly BurstButton[] NIN =
        {
            new(60, "Kassatsu", 2264u, 2264u),
            new(120, "Dokumori", 36957u, 36957u),
            new(90, "Bunshin", 16493u, 16493u),
            new(60, "Kunais Bane", 36958u, 36958u),
            new(60, "Dream Within A Dream", 3566u, 3566u),
            new(120, "Ten Chi Jin", 7403u, 7403u),
            new(120, "Meisui", 16489u, 16489u),
        };

        private static readonly BurstButton[] SAM =
        {
            new(60, "Meikyo Shisui", 7499u, 7499u),
            new(120, "Ikishoten", 16482u, 16482u),
            new(120, "Senei", 16481u, 16481u),
        };

        private static readonly BurstButton[] RPR =
        {
            new(30, "Soul Slice", 24380u, 24380u),
            new(120, "Arcane Circle", 24405u, 24405u),
            new(60, "Gluttony", 24393u, 24393u),
        };

        private static readonly BurstButton[] VPR =
        {
            new(120, "Serpents Ire", 34647u, 34647u),
            new(30, "Vicewinder", 34620u, 34620u),
        };

        private static readonly BurstButton[] BRD =
        {
            new(120, "Wanderers Minuet", 3559u, 3559u),
            new(120, "Battle Voice", 118u, 118u),
            new(120, "Radiant Finale", 25785u, 25785u),
            new(120, "Raging Strikes", 101u, 101u),
            new(120, "Barrage", 107u, 107u),
            new(60, "Sidewinder", 3562u, 3562u),
        };

        private static readonly BurstButton[] MCH =
        {
            new(60, "Reassemble", 2876u, 2876u),
            new(30, "Air Anchor", 16500u, 16500u),
            new(30, "Check Mate", 36980u, 36980u),
            new(30, "Double Check", 36979u, 36979u),
            new(30, "Drill", 16498u, 16498u),
            new(120, "Barrel Stabilizer", 7414u, 7414u),
            new(60, "Chainsaw", 25788u, 25788u),
            new(120, "Wildfire", 2878u, 2878u),
        };

        private static readonly BurstButton[] DNC =
        {
            new(30, "Standard Step", 15997u, 15997u, 36984u),
            new(120, "Technical Step", 15998u, 15998u),
            new(120, "Devilment", 16011u, 16011u),
            new(60, "Flourish", 16013u, 16013u),
        };

        private static readonly BurstButton[] BLM =
        {
            new(60, "Swiftcast", 7561u, 7561u),
            new(120, "Amplifier", 25796u, 25796u),
            new(120, "Ley Lines", 3573u, 3573u),
            new(120, "Manafont", 158u, 158u),
            new(60, "Triplecast", 7421u, 7421u),
        };

        private static readonly BurstButton[] SMN =
        {
            new(60, "Summon Solar Bahamut", 36992u, 36992u),
            new(120, "Searing Light", 25801u, 25801u),
            new(60, "Energy Drain", 16508u, 16508u),
            new(60, "Swiftcast", 7561u, 7561u),
        };

        private static readonly BurstButton[] RDM =
        {
            new(60, "Swiftcast", 7561u, 7561u),
            new(30, "Fleche", 7517u, 7517u),
            new(60, "Acceleration", 7518u, 7518u),
            new(120, "Embolden", 7520u, 7520u),
            new(120, "Manafication", 7521u, 7521u),
            new(30, "Contre Sixte", 7519u, 7519u),
            new(30, "Engagement", 16527u, 16527u),
            new(30, "Corps-a-corps", 7506u, 7506u),
        };

        private static readonly BurstButton[] PCT =
        {
            new(30, "Pom Muse", 34670u, 34670u),
            new(60, "Striking Muse", 34674u, 34674u),
            new(120, "Starry Muse", 34675u, 34675u),
            new(30, "Winged Muse", 34671u, 34671u),
            new(30, "Mog of the Ages", 34676u, 34676u),
            new(60, "Swiftcast", 7561u, 7561u),
            new(30, "Clawed Muse", 34672u, 34672u),
        };

        public static BurstButton[] ForJob(uint jobId) => jobId switch
        {
            19 => PLD,
            21 => WAR,
            32 => DRK,
            37 => GNB,
            24 => WHM,
            28 => SCH,
            33 => AST,
            40 => SGE,
            20 => MNK,
            22 => DRG,
            30 => NIN,
            34 => SAM,
            39 => RPR,
            41 => VPR,
            23 => BRD,
            31 => MCH,
            38 => DNC,
            25 => BLM,
            27 => SMN,
            35 => RDM,
            42 => PCT,
            _ => [],
        };

        public static string? SelfCheck()
        {
            BurstButton[][] all = [PLD, WAR, DRK, GNB, WHM, SCH, AST, SGE, MNK, DRG, NIN, SAM, RPR, VPR, BRD, MCH, DNC, BLM, SMN, RDM, PCT];
            if (all.Length != 21)
                return "Expected a burst list for each combat job.";
            foreach (var list in all)
            {
                if (list.Length < 2)
                    return "A job burst list is too short.";
                foreach (var button in list)
                {
                    if (button.Ids.Length == 0 || button.Name.Length == 0)
                        return "A burst button is empty.";
                    if (button.Bucket is not 30 and not 60 and not 90 and not 120 and not 180)
                        return "A burst bucket is not a clock mark.";
                }
            }

            return null;
        }
    }
}

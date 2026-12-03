using System.Collections.Generic;

namespace BardSongTracker.Openers
{
    internal enum StepKind : byte
    {
        Action = 0,
        Potion = 1,
        Dance = 2,
    }

    internal readonly struct OpenerStep
    {
        public OpenerStep(StepKind kind, string name, uint iconAction, params uint[] ids)
        {
            Kind = kind;
            Name = name;
            IconAction = iconAction;
            Ids = ids;
        }

        public StepKind Kind { get; }
        public string Name { get; }
        public uint IconAction { get; }
        public uint[] Ids { get; }
    }

    internal sealed class JobOpener
    {
        public JobOpener(uint jobId, string abbreviation, string jobName, string title, OpenerStep[] steps)
            : this(jobId, abbreviation, jobName, "standard", title, steps)
        {
        }

        public JobOpener(uint jobId, string abbreviation, string jobName, string id, string title, OpenerStep[] steps)
        {
            JobId = jobId;
            Abbreviation = abbreviation;
            JobName = jobName;
            Id = id;
            Title = title;
            Steps = steps;
        }

        public uint JobId { get; }
        public string Abbreviation { get; }
        public string JobName { get; }
        public string Id { get; }
        public string Title { get; }
        public OpenerStep[] Steps { get; }
    }

    internal static class OpenerCatalog
    {
        public const uint PotionIcon = 20710;

        private static readonly JobOpener[] All =
        {
            new(19, "PLD", "Paladin", "Standard", new OpenerStep[]
            {
                new(StepKind.Action, "Holy Spirit", 7384u, 7384u),
                new(StepKind.Action, "Fast Blade", 9u, 9u),
                new(StepKind.Action, "Riot Blade", 15u, 15u),
                new(StepKind.Potion, "Tincture of Strength", PotionIcon),
                new(StepKind.Action, "Royal Authority", 3539u, 3539u),
                new(StepKind.Action, "Fight Or Flight", 20u, 20u),
                new(StepKind.Action, "Imperator", 36921u, 36921u),
                new(StepKind.Action, "Confiteor", 16459u, 16459u),
                new(StepKind.Action, "Circle Of Scorn", 23u, 23u),
                new(StepKind.Action, "Expiacion", 25747u, 25747u),
                new(StepKind.Action, "Blade Of Faith", 25748u, 25748u),
                new(StepKind.Action, "Intervene", 16461u, 16461u),
                new(StepKind.Action, "Blade Of Truth", 25749u, 25749u),
                new(StepKind.Action, "Intervene", 16461u, 16461u),
                new(StepKind.Action, "Blade Of Valor", 25750u, 25750u),
                new(StepKind.Action, "Blade Of Honor", 36922u, 36922u),
                new(StepKind.Action, "Goring Blade", 3538u, 3538u),
                new(StepKind.Action, "Atonement", 16460u, 16460u),
                new(StepKind.Action, "Supplication", 36918u, 36918u),
                new(StepKind.Action, "Sepulchre", 36919u, 36919u),
                new(StepKind.Action, "Holy Spirit", 7384u, 7384u),
            }),
            new(21, "WAR", "Warrior", "Standard", new OpenerStep[]
            {
                new(StepKind.Action, "Heavy Swing / Tomahawk", 31u, 31u, 46u),
                new(StepKind.Action, "Infuriate", 52u, 52u),
                new(StepKind.Action, "Maim", 37u, 37u),
                new(StepKind.Action, "Storms Eye", 45u, 45u),
                new(StepKind.Action, "Heavy Swing", 31u, 31u),
                new(StepKind.Action, "Inner Release", 7389u, 7389u),
                new(StepKind.Potion, "Tincture of Strength", PotionIcon),
                new(StepKind.Action, "Inner Chaos", 16465u, 16465u),
                new(StepKind.Action, "Upheaval", 7387u, 7387u),
                new(StepKind.Action, "Onslaught", 7386u, 7386u),
                new(StepKind.Action, "Fell Cleave", 3549u, 3549u),
                new(StepKind.Action, "Onslaught", 7386u, 7386u),
                new(StepKind.Action, "Fell Cleave", 3549u, 3549u),
                new(StepKind.Action, "Onslaught", 7386u, 7386u),
                new(StepKind.Action, "Fell Cleave", 3549u, 3549u),
                new(StepKind.Action, "Primal Wrath", 36924u, 36924u),
                new(StepKind.Action, "Infuriate", 52u, 52u),
                new(StepKind.Action, "Primal Rend", 25753u, 25753u),
                new(StepKind.Action, "Primal Ruination", 36925u, 36925u),
                new(StepKind.Action, "Inner Chaos", 16465u, 16465u),
                new(StepKind.Action, "Maim", 37u, 37u),
                new(StepKind.Action, "Storms Path", 42u, 42u),
                new(StepKind.Action, "Heavy Swing", 31u, 31u),
                new(StepKind.Action, "Fell Cleave", 3549u, 3549u),
                new(StepKind.Action, "Infuriate", 52u, 52u),
                new(StepKind.Action, "Inner Chaos", 16465u, 16465u),
            }),
            new(32, "DRK", "Dark Knight", "Standard", new OpenerStep[]
            {
                new(StepKind.Action, "Unmend", 3624u, 3624u, 36926u, 3617u),
                new(StepKind.Potion, "Tincture of Strength", PotionIcon),
                new(StepKind.Action, "Hard Slash", 3617u, 3617u),
                new(StepKind.Action, "Edge Of Shadow", 16470u, 16470u),
                new(StepKind.Action, "Living Shadow", 16472u, 16472u),
                new(StepKind.Action, "Syphon Strike", 3623u, 3623u),
                new(StepKind.Action, "Souleater", 3632u, 3632u),
                new(StepKind.Action, "Delirium", 7390u, 7390u),
                new(StepKind.Action, "Disesteem", 36932u, 36932u),
                new(StepKind.Action, "Salted Earth", 3639u, 3639u),
                new(StepKind.Action, "Scarlet Delirium", 36928u, 36928u),
                new(StepKind.Action, "Shadowbringer", 25757u, 25757u),
                new(StepKind.Action, "Comeuppance", 36929u, 36929u),
                new(StepKind.Action, "Carve And Spit", 3643u, 3643u),
                new(StepKind.Action, "Torcleaver", 36930u, 36930u),
                new(StepKind.Action, "Shadowbringer", 25757u, 25757u),
                new(StepKind.Action, "Bloodspiller", 7392u, 7392u),
                new(StepKind.Action, "Salt And Darkness", 25755u, 25755u),
            }),
            new(37, "GNB", "Gunbreaker", "Fast, normal No Mercy", new OpenerStep[]
            {
                new(StepKind.Action, "Lightning Shot", 16143u, 16143u),
                new(StepKind.Action, "Bloodfest", 16164u, 16164u),
                new(StepKind.Action, "Keen Edge", 16137u, 16137u),
                new(StepKind.Action, "Brutal Shell", 16139u, 16139u),
                new(StepKind.Action, "No Mercy", 16138u, 16138u),
                new(StepKind.Potion, "Tincture of Strength", PotionIcon),
                new(StepKind.Action, "Gnashing Fang", 16146u, 16146u),
                new(StepKind.Action, "Jugular Rip", 16156u, 16156u),
                new(StepKind.Action, "Double Down", 25760u, 25760u),
                new(StepKind.Action, "Blasting Zone", 16165u, 16165u),
                new(StepKind.Action, "Bow Shock", 16159u, 16159u),
                new(StepKind.Action, "Sonic Break", 16153u, 16153u),
                new(StepKind.Action, "Savage Claw", 16147u, 16147u),
                new(StepKind.Action, "Abdomen Tear", 16157u, 16157u),
                new(StepKind.Action, "Wicked Talon", 16150u, 16150u),
                new(StepKind.Action, "Eye Gouge", 16158u, 16158u),
                new(StepKind.Action, "Reign Of Beasts", 36937u, 36937u),
                new(StepKind.Action, "Noble Blood", 36938u, 36938u),
                new(StepKind.Action, "Lion Heart", 36939u, 36939u),
                new(StepKind.Action, "Solid Barrel", 16145u, 16145u),
                new(StepKind.Action, "Gnashing Fang", 16146u, 16146u),
                new(StepKind.Action, "Jugular Rip", 16156u, 16156u),
                new(StepKind.Action, "Savage Claw", 16147u, 16147u),
                new(StepKind.Action, "Abdomen Tear", 16157u, 16157u),
                new(StepKind.Action, "Wicked Talon", 16150u, 16150u),
                new(StepKind.Action, "Eye Gouge", 16158u, 16158u),
            }),
            new(24, "WHM", "White Mage", "Standard", new OpenerStep[]
            {
                new(StepKind.Action, "Glare 3", 25859u, 25859u),
                new(StepKind.Potion, "Tincture of Mind", PotionIcon),
                new(StepKind.Action, "Dia", 16532u, 16532u),
                new(StepKind.Action, "Glare 3", 25859u, 25859u),
                new(StepKind.Action, "Glare 3", 25859u, 25859u),
                new(StepKind.Action, "Presence Of Mind", 136u, 136u),
                new(StepKind.Action, "Glare 4", 37009u, 37009u),
                new(StepKind.Action, "Afflatus Misery", 16535u, 16535u),
                new(StepKind.Action, "Assize", 3571u, 3571u),
                new(StepKind.Action, "Glare 4", 37009u, 37009u),
                new(StepKind.Action, "Glare 4", 37009u, 37009u),
                new(StepKind.Action, "Glare 3", 25859u, 25859u),
                new(StepKind.Action, "Glare 3", 25859u, 25859u),
                new(StepKind.Action, "Glare 3", 25859u, 25859u),
                new(StepKind.Action, "Glare 3", 25859u, 25859u),
                new(StepKind.Action, "Glare 3", 25859u, 25859u),
                new(StepKind.Action, "Dia", 16532u, 16532u),
            }),
            new(28, "SCH", "Scholar", "Standard", new OpenerStep[]
            {
                new(StepKind.Action, "Broil 4", 25865u, 25865u),
                new(StepKind.Potion, "Tincture of Mind", PotionIcon),
                new(StepKind.Action, "Aetherflow / Biolysis", 166u, 166u, 16540u),
                new(StepKind.Action, "Dissipation", 3587u, 3587u),
                new(StepKind.Action, "Broil 4", 25865u, 25865u),
                new(StepKind.Action, "Chain Stratagem", 7436u, 7436u),
                new(StepKind.Action, "Broil 4", 25865u, 25865u),
                new(StepKind.Action, "Energy Drain", 167u, 167u),
                new(StepKind.Action, "Broil 4", 25865u, 25865u),
                new(StepKind.Action, "Energy Drain", 167u, 167u),
                new(StepKind.Action, "Broil 4", 25865u, 25865u),
                new(StepKind.Action, "Energy Drain", 167u, 167u),
                new(StepKind.Action, "Dissipation / Broil 4", 3587u, 3587u, 25865u),
                new(StepKind.Action, "Aetherflow", 166u, 166u),
                new(StepKind.Action, "Broil 4", 25865u, 25865u),
                new(StepKind.Action, "Baneful Impaction", 37012u, 37012u),
                new(StepKind.Action, "Broil 4", 25865u, 25865u),
                new(StepKind.Action, "Energy Drain", 167u, 167u),
                new(StepKind.Action, "Broil 4", 25865u, 25865u),
                new(StepKind.Action, "Energy Drain", 167u, 167u),
                new(StepKind.Action, "Broil 4", 25865u, 25865u),
                new(StepKind.Action, "Energy Drain", 167u, 167u),
                new(StepKind.Action, "Biolysis", 16540u, 16540u),
            }),
            new(33, "AST", "Astrologian", "Standard", new OpenerStep[]
            {
                new(StepKind.Action, "Earthly Star", 7439u, 7439u),
                new(StepKind.Action, "Fall Malefic", 25871u, 25871u),
                new(StepKind.Potion, "Tincture of Mind", PotionIcon),
                new(StepKind.Action, "Combust 3", 16554u, 16554u),
                new(StepKind.Action, "Lightspeed", 3606u, 3606u),
                new(StepKind.Action, "Fall Malefic", 25871u, 25871u),
                new(StepKind.Action, "Fall Malefic", 25871u, 25871u),
                new(StepKind.Action, "Divination", 16552u, 16552u),
                new(StepKind.Action, "Balance", 37023u, 37023u),
                new(StepKind.Action, "Fall Malefic", 25871u, 25871u),
                new(StepKind.Action, "Lord Of Crowns", 7444u, 7444u),
                new(StepKind.Action, "Umbral Draw", 37018u, 37018u),
                new(StepKind.Action, "Fall Malefic", 25871u, 25871u),
                new(StepKind.Action, "Spear", 37026u, 37026u),
                new(StepKind.Action, "Oracle", 37029u, 37029u),
                new(StepKind.Action, "Fall Malefic", 25871u, 25871u),
                new(StepKind.Action, "Fall Malefic", 25871u, 25871u),
                new(StepKind.Action, "Fall Malefic", 25871u, 25871u),
                new(StepKind.Action, "Fall Malefic", 25871u, 25871u),
                new(StepKind.Action, "Fall Malefic", 25871u, 25871u),
                new(StepKind.Action, "Combust 3", 16554u, 16554u),
                new(StepKind.Action, "Fall Malefic", 25871u, 25871u),
            }),
            new(40, "SGE", "Sage", "Toxikon", new OpenerStep[]
            {
                new(StepKind.Action, "Eukrasia", 24290u, 24290u),
                new(StepKind.Potion, "Tincture of Mind", PotionIcon),
                new(StepKind.Action, "Toxikon 2", 24316u, 24316u),
                new(StepKind.Action, "Eukrasian Dosis 3", 24314u, 24314u),
                new(StepKind.Action, "Dosis 3", 24312u, 24312u),
                new(StepKind.Action, "Dosis 3", 24312u, 24312u),
                new(StepKind.Action, "Dosis 3", 24312u, 24312u),
                new(StepKind.Action, "Phlegma 3", 24313u, 24313u),
                new(StepKind.Action, "Psyche", 37033u, 37033u),
                new(StepKind.Action, "Phlegma 3", 24313u, 24313u),
                new(StepKind.Action, "Dosis 3", 24312u, 24312u),
                new(StepKind.Action, "Dosis 3", 24312u, 24312u),
                new(StepKind.Action, "Dosis 3", 24312u, 24312u),
                new(StepKind.Action, "Dosis 3", 24312u, 24312u),
                new(StepKind.Action, "Eukrasia", 24290u, 24290u),
                new(StepKind.Action, "Eukrasian Dosis 3", 24314u, 24314u),
                new(StepKind.Action, "Dosis 3", 24312u, 24312u),
                new(StepKind.Action, "Dosis 3", 24312u, 24312u),
                new(StepKind.Action, "Dosis 3", 24312u, 24312u),
            }),
            new(20, "MNK", "Monk", "Lunar", new OpenerStep[]
            {
                new(StepKind.Action, "Forbidden Meditation", 36942u, 36942u),
                new(StepKind.Action, "Form Shift", 4262u, 4262u),
                new(StepKind.Action, "Dragon Kick", 74u, 74u),
                new(StepKind.Action, "Perfect Balance", 69u, 69u),
                new(StepKind.Potion, "Tincture of Strength", PotionIcon),
                new(StepKind.Action, "Leaping Opo", 36945u, 36945u),
                new(StepKind.Action, "Dragon Kick", 74u, 74u),
                new(StepKind.Action, "Brotherhood", 7396u, 7396u),
                new(StepKind.Action, "Riddle Of Fire", 7395u, 7395u),
                new(StepKind.Action, "Leaping Opo", 36945u, 36945u),
                new(StepKind.Action, "The Forbidden Chakra", 3547u, 3547u),
                new(StepKind.Action, "Riddle Of Wind", 25766u, 25766u),
                new(StepKind.Action, "Elixir Burst", 36948u, 36948u),
                new(StepKind.Action, "Dragon Kick", 74u, 74u),
                new(StepKind.Action, "Winds Reply", 36949u, 36949u),
                new(StepKind.Action, "Fires Reply", 36950u, 36950u),
                new(StepKind.Action, "Leaping Opo", 36945u, 36945u),
                new(StepKind.Action, "Perfect Balance", 69u, 69u),
                new(StepKind.Action, "Dragon Kick", 74u, 74u),
                new(StepKind.Action, "Leaping Opo", 36945u, 36945u),
                new(StepKind.Action, "Dragon Kick", 74u, 74u),
                new(StepKind.Action, "Elixir Burst", 36948u, 36948u),
                new(StepKind.Action, "Leaping Opo", 36945u, 36945u),
            }),
            new(22, "DRG", "Dragoon", "Standard", new OpenerStep[]
            {
                new(StepKind.Action, "True Thrust", 75u, 75u),
                new(StepKind.Action, "Spiral Blow", 36955u, 36955u),
                new(StepKind.Action, "Lance Charge", 85u, 85u),
                new(StepKind.Potion, "Tincture of Strength", PotionIcon),
                new(StepKind.Action, "Chaotic Spring", 25772u, 25772u),
                new(StepKind.Action, "Battle Litany", 3557u, 3557u),
                new(StepKind.Action, "Geirskogul", 3555u, 3555u),
                new(StepKind.Action, "Wheeling Thrust", 3556u, 3556u),
                new(StepKind.Action, "High Jump", 16478u, 16478u),
                new(StepKind.Action, "Life Surge", 83u, 83u),
                new(StepKind.Action, "Drakesbane", 36952u, 36952u),
                new(StepKind.Action, "Dragonfire Dive", 96u, 96u),
                new(StepKind.Action, "Nastrond", 7400u, 7400u),
                new(StepKind.Action, "Raiden Thrust", 16479u, 16479u),
                new(StepKind.Action, "Stardiver", 16480u, 16480u),
                new(StepKind.Action, "Lance Barrage", 36954u, 36954u),
                new(StepKind.Action, "Starcross", 36956u, 36956u),
                new(StepKind.Action, "Life Surge", 83u, 83u),
                new(StepKind.Action, "Heavens Thrust", 25771u, 25771u),
                new(StepKind.Action, "Rise Of The Dragon", 36953u, 36953u),
                new(StepKind.Action, "Mirage Dive", 7399u, 7399u),
                new(StepKind.Action, "Fang And Claw", 3554u, 3554u),
                new(StepKind.Action, "Drakesbane", 36952u, 36952u),
                new(StepKind.Action, "Raiden Thrust", 16479u, 16479u),
                new(StepKind.Action, "Wyrmwind Thrust", 25773u, 25773u),
            }),
            new(30, "NIN", "Ninja", "4th GCD Kunai", new OpenerStep[]
            {
                new(StepKind.Action, "Ten", 2259u, 2259u),
                new(StepKind.Action, "Chi", 2261u, 18806u, 2261u),
                new(StepKind.Action, "Jin", 2263u, 18807u, 2263u),
                new(StepKind.Action, "Suiton", 2271u, 2271u),
                new(StepKind.Action, "Kassatsu", 2264u, 2264u),
                new(StepKind.Action, "Spinning Edge", 2240u, 2240u),
                new(StepKind.Potion, "Tincture of Dexterity", PotionIcon),
                new(StepKind.Action, "Gust Slash", 2242u, 2242u),
                new(StepKind.Action, "Dokumori", 36957u, 36957u),
                new(StepKind.Action, "Bunshin", 16493u, 16493u),
                new(StepKind.Action, "Phantom Kamaitachi", 25774u, 25774u),
                new(StepKind.Action, "Armor Crush", 3563u, 3563u),
                new(StepKind.Action, "Kunais Bane", 36958u, 36958u),
                new(StepKind.Action, "Chi / Ten", 2261u, 18806u, 2261u, 18805u, 2259u),
                new(StepKind.Action, "Jin", 2263u, 18807u, 2263u),
                new(StepKind.Action, "Hyosho Ranryu", 16492u, 16492u),
                new(StepKind.Action, "Dream Within A Dream", 3566u, 3566u),
                new(StepKind.Action, "Ten", 2259u, 2259u),
                new(StepKind.Action, "Chi", 2261u, 18806u, 2261u),
                new(StepKind.Action, "Raiton", 2267u, 2267u),
                new(StepKind.Action, "Ten Chi Jin", 7403u, 7403u),
                new(StepKind.Action, "TCJ Fuma Shuriken Ten", 18873u, 18873u),
                new(StepKind.Action, "TCJ Raiton", 18877u, 18877u),
                new(StepKind.Action, "TCJ Suiton", 18881u, 18881u),
                new(StepKind.Action, "Meisui", 16489u, 16489u),
                new(StepKind.Action, "Fleeting Raiju", 25778u, 25778u),
                new(StepKind.Action, "Zesho Meppo", 36960u, 36960u),
                new(StepKind.Action, "Tenri Jendo", 36961u, 36961u),
                new(StepKind.Action, "Fleeting Raiju", 25778u, 25778u),
                new(StepKind.Action, "Bhavacakra", 7402u, 7402u),
                new(StepKind.Action, "Ten", 2259u, 2259u),
                new(StepKind.Action, "Chi", 2261u, 18806u, 2261u),
                new(StepKind.Action, "Raiton", 2267u, 2267u),
                new(StepKind.Action, "Fleeting Raiju", 25778u, 25778u),
            }),
            new(34, "SAM", "Samurai", "Standard", new OpenerStep[]
            {
                new(StepKind.Action, "Meikyo Shisui", 7499u, 7499u),
                new(StepKind.Action, "True North", 7546u, 7546u),
                new(StepKind.Action, "Gekko", 7481u, 7481u),
                new(StepKind.Potion, "Tincture of Strength", PotionIcon),
                new(StepKind.Action, "Kasha", 7482u, 7482u),
                new(StepKind.Action, "Ikishoten", 16482u, 16482u),
                new(StepKind.Action, "Yukikaze", 7480u, 7480u),
                new(StepKind.Action, "Tendo Setsugekka", 36966u, 36966u),
                new(StepKind.Action, "Senei", 16481u, 16481u),
                new(StepKind.Action, "Tendo Kaeshi Setsugekka", 36968u, 36968u),
                new(StepKind.Action, "Meikyo Shisui", 7499u, 7499u),
                new(StepKind.Action, "Gekko", 7481u, 7481u),
                new(StepKind.Action, "Zanshin", 36964u, 36964u),
                new(StepKind.Action, "Higanbana", 7489u, 7489u),
                new(StepKind.Action, "Ogi Namikiri", 25781u, 25781u),
                new(StepKind.Action, "Shoha", 16487u, 16487u),
                new(StepKind.Action, "Kaeshi Namikiri", 25782u, 25782u),
                new(StepKind.Action, "Kasha", 7482u, 7482u),
                new(StepKind.Action, "Shinten", 7490u, 7490u),
                new(StepKind.Action, "Gekko", 7481u, 7481u),
                new(StepKind.Action, "Gyoten", 7492u, 7492u),
                new(StepKind.Action, "Gyofu", 36963u, 36963u),
                new(StepKind.Action, "Yukikaze", 7480u, 7480u),
                new(StepKind.Action, "Shinten", 7490u, 7490u),
                new(StepKind.Action, "Tendo Setsugekka", 36966u, 36966u),
                new(StepKind.Action, "Gyoten", 7492u, 7492u),
                new(StepKind.Action, "Tendo Kaeshi Setsugekka", 36968u, 36968u),
            }),
            new(39, "RPR", "Reaper", "Standard", new OpenerStep[]
            {
                new(StepKind.Action, "Soulsow", 24387u, 24387u),
                new(StepKind.Action, "Harpe", 24386u, 24386u),
                new(StepKind.Action, "Shadow Of Death", 24378u, 24378u),
                new(StepKind.Potion, "Tincture of Strength", PotionIcon),
                new(StepKind.Action, "Soul Slice", 24380u, 24380u),
                new(StepKind.Action, "Arcane Circle", 24405u, 24405u),
                new(StepKind.Action, "Gluttony", 24393u, 24393u),
                new(StepKind.Action, "Executioners Gallows / Executioners Gibbet", 36971u, 36971u, 36970u),
                new(StepKind.Action, "Executioners Gibbet / Executioners Gallows", 36970u, 36970u, 36971u),
                new(StepKind.Action, "Soul Slice", 24380u, 24380u),
                new(StepKind.Action, "Plentiful Harvest", 24385u, 24385u),
                new(StepKind.Action, "Enshroud", 24394u, 24394u),
                new(StepKind.Action, "Void Reaping", 24395u, 24395u),
                new(StepKind.Action, "Sacrificium", 36969u, 36969u),
                new(StepKind.Action, "Cross Reaping", 24396u, 24396u),
                new(StepKind.Action, "Lemures Slice", 24399u, 24399u),
                new(StepKind.Action, "Void Reaping", 24395u, 24395u),
                new(StepKind.Action, "Cross Reaping", 24396u, 24396u),
                new(StepKind.Action, "Lemures Slice", 24399u, 24399u),
                new(StepKind.Action, "Communio", 24398u, 24398u),
                new(StepKind.Action, "Perfectio", 36973u, 36973u),
                new(StepKind.Action, "Unveiled Gallows / Unveiled Gibbet", 24391u, 24391u, 24390u),
                new(StepKind.Action, "Gallows / Gibbet", 24383u, 24383u, 24382u),
                new(StepKind.Action, "Shadow Of Death", 24378u, 24378u),
                new(StepKind.Action, "Slice", 24373u, 24373u),
            }),
            new(41, "VPR", "Viper", "Standard", new OpenerStep[]
            {
                new(StepKind.Action, "Reaving Fangs", 34607u, 34607u),
                new(StepKind.Action, "Serpents Ire", 34647u, 34647u),
                new(StepKind.Action, "Swiftskins Sting", 34609u, 34609u),
                new(StepKind.Action, "Vicewinder", 34620u, 34620u),
                new(StepKind.Potion, "Tincture of Dexterity", PotionIcon),
                new(StepKind.Action, "Hunters Coil", 34621u, 34621u),
                new(StepKind.Action, "Twinfang Bite", 34636u, 34636u),
                new(StepKind.Action, "Twinblood Bite", 34637u, 34637u),
                new(StepKind.Action, "Swiftskins Coil", 34622u, 34622u),
                new(StepKind.Action, "Twinblood Bite", 34637u, 34637u),
                new(StepKind.Action, "Twinfang Bite", 34636u, 34636u),
                new(StepKind.Action, "Reawaken", 34626u, 34626u),
                new(StepKind.Action, "First Generation", 34627u, 34627u),
                new(StepKind.Action, "First Legacy", 34640u, 34640u),
                new(StepKind.Action, "Second Generation", 34628u, 34628u),
                new(StepKind.Action, "Second Legacy", 34641u, 34641u),
                new(StepKind.Action, "Third Generation", 34629u, 34629u),
                new(StepKind.Action, "Third Legacy", 34642u, 34642u),
                new(StepKind.Action, "Fourth Generation", 34630u, 34630u),
                new(StepKind.Action, "Fourth Legacy", 34643u, 34643u),
                new(StepKind.Action, "Ouroboros", 34631u, 34631u),
                new(StepKind.Action, "Uncoiled Fury", 34633u, 34633u),
                new(StepKind.Action, "Uncoiled Twinfang", 34644u, 34644u),
                new(StepKind.Action, "Uncoiled Twinblood", 34645u, 34645u),
                new(StepKind.Action, "Uncoiled Fury", 34633u, 34633u),
                new(StepKind.Action, "Uncoiled Twinfang", 34644u, 34644u),
                new(StepKind.Action, "Uncoiled Twinblood", 34645u, 34645u),
                new(StepKind.Action, "Hindsting Strike", 34612u, 34612u),
                new(StepKind.Action, "Death Rattle", 34634u, 34634u),
                new(StepKind.Action, "Vicewinder", 34620u, 34620u),
                new(StepKind.Action, "Swiftskins Coil / Hunters Coil", 34622u, 34622u, 34621u),
                new(StepKind.Action, "Twinblood Bite / Twinfang Bite", 34637u, 34637u, 34636u),
                new(StepKind.Action, "Twinfang Bite / Twinblood Bite", 34636u, 34636u, 34637u),
                new(StepKind.Action, "Hunters Coil / Swiftskins Coil", 34621u, 34621u, 34622u),
                new(StepKind.Action, "Twinfang Bite / Twinblood Bite", 34636u, 34636u, 34637u),
                new(StepKind.Action, "Twinblood Bite / Twinfang Bite", 34637u, 34637u, 34636u),
            }),
            new(23, "BRD", "Bard", "Standard", new OpenerStep[]
            {
                new(StepKind.Action, "Stormbite", 7407u, 7407u),
                new(StepKind.Action, "Wanderers Minuet", 3559u, 3559u),
                new(StepKind.Action, "Empyreal Arrow", 3558u, 3558u),
                new(StepKind.Action, "Caustic Bite", 7406u, 7406u),
                new(StepKind.Potion, "Tincture of Dexterity", PotionIcon),
                new(StepKind.Action, "Battle Voice", 118u, 118u),
                new(StepKind.Action, "Refulgent Arrow / Burst Shot", 7409u, 7409u, 16495u),
                new(StepKind.Action, "Radiant Finale", 25785u, 25785u),
                new(StepKind.Action, "Refulgent Arrow / Raging Strikes", 7409u, 7409u, 101u),
                new(StepKind.Action, "Burst Shot", 16495u, 16495u),
                new(StepKind.Action, "Radiant Encore", 36977u, 36977u),
                new(StepKind.Action, "Barrage", 107u, 107u),
                new(StepKind.Action, "Refulgent Arrow", 7409u, 7409u),
                new(StepKind.Action, "Sidewinder", 3562u, 3562u),
                new(StepKind.Action, "Resonant Arrow", 36976u, 36976u),
                new(StepKind.Action, "Refulgent Arrow / Empyreal Arrow", 7409u, 7409u, 3558u),
                new(StepKind.Action, "Refulgent Arrow / Burst Shot", 7409u, 7409u, 16495u),
                new(StepKind.Action, "Burst Shot", 16495u, 16495u),
                new(StepKind.Action, "Refulgent Arrow / Iron Jaws", 7409u, 7409u, 3560u),
                new(StepKind.Action, "Burst Shot", 16495u, 16495u),
            }),
            new(31, "MCH", "Machinist", "Standard", new OpenerStep[]
            {
                new(StepKind.Action, "Reassemble", 2876u, 2876u),
                new(StepKind.Potion, "Tincture of Dexterity", PotionIcon),
                new(StepKind.Action, "Air Anchor", 16500u, 16500u),
                new(StepKind.Action, "Check Mate", 36980u, 36980u),
                new(StepKind.Action, "Double Check", 36979u, 36979u),
                new(StepKind.Action, "Drill", 16498u, 16498u),
                new(StepKind.Action, "Barrel Stabilizer", 7414u, 7414u),
                new(StepKind.Action, "Chainsaw", 25788u, 25788u),
                new(StepKind.Action, "Excavator", 36981u, 36981u),
                new(StepKind.Action, "Automaton Queen", 16501u, 16501u),
                new(StepKind.Action, "Reassemble", 2876u, 2876u),
                new(StepKind.Action, "Drill", 16498u, 16498u),
                new(StepKind.Action, "Check Mate", 36980u, 36980u),
                new(StepKind.Action, "Wildfire", 2878u, 2878u),
                new(StepKind.Action, "Full Metal Field", 36982u, 36982u),
                new(StepKind.Action, "Hypercharge", 17209u, 17209u),
                new(StepKind.Action, "Double Check", 36979u, 36979u),
                new(StepKind.Action, "Blazing Shot", 36978u, 36978u),
                new(StepKind.Action, "Check Mate", 36980u, 36980u),
                new(StepKind.Action, "Blazing Shot", 36978u, 36978u),
                new(StepKind.Action, "Double Check", 36979u, 36979u),
                new(StepKind.Action, "Blazing Shot", 36978u, 36978u),
                new(StepKind.Action, "Check Mate", 36980u, 36980u),
                new(StepKind.Action, "Blazing Shot", 36978u, 36978u),
                new(StepKind.Action, "Double Check", 36979u, 36979u),
                new(StepKind.Action, "Blazing Shot", 36978u, 36978u),
                new(StepKind.Action, "Check Mate", 36980u, 36980u),
                new(StepKind.Action, "Drill", 16498u, 16498u),
                new(StepKind.Action, "Double Check", 36979u, 36979u),
                new(StepKind.Action, "Check Mate", 36980u, 36980u),
                new(StepKind.Action, "Heated Split Shot", 7411u, 7411u),
                new(StepKind.Action, "Double Check", 36979u, 36979u),
                new(StepKind.Action, "Heated Slug Shot", 7412u, 7412u),
                new(StepKind.Action, "Heated Clean Shot", 7413u, 7413u),
            }),
            new(38, "DNC", "Dancer", "15 second", new OpenerStep[]
            {
                new(StepKind.Action, "Standard Step", 15997u, 15997u),
                new(StepKind.Dance, "Dance Step", 15999u, 15999u, 16000u, 16001u, 16002u),
                new(StepKind.Dance, "Dance Step", 15999u, 15999u, 16000u, 16001u, 16002u),
                new(StepKind.Action, "Peloton", 7557u, 7557u),
                new(StepKind.Potion, "Tincture of Dexterity", PotionIcon),
                new(StepKind.Action, "Standard Finish 2", 16192u, 16192u),
                new(StepKind.Action, "Technical Step", 15998u, 15998u),
                new(StepKind.Dance, "Dance Step", 15999u, 15999u, 16000u, 16001u, 16002u),
                new(StepKind.Dance, "Dance Step", 15999u, 15999u, 16000u, 16001u, 16002u),
                new(StepKind.Dance, "Dance Step", 15999u, 15999u, 16000u, 16001u, 16002u),
                new(StepKind.Dance, "Dance Step", 15999u, 15999u, 16000u, 16001u, 16002u),
                new(StepKind.Action, "Technical Finish 4", 16196u, 16196u),
                new(StepKind.Action, "Devilment", 16011u, 16011u),
                new(StepKind.Action, "Tillana", 25790u, 25790u),
                new(StepKind.Action, "Flourish", 16013u, 16013u),
                new(StepKind.Action, "Dance Of The Dawn", 36985u, 36985u),
                new(StepKind.Action, "Fan Dance 4", 25791u, 25791u),
                new(StepKind.Action, "Last Dance", 36983u, 36983u),
                new(StepKind.Action, "Fan Dance 3", 16009u, 16009u),
                new(StepKind.Action, "Finishing Move", 36984u, 36984u),
                new(StepKind.Action, "Starfall Dance", 25792u, 25792u),
                new(StepKind.Action, "Saber Dance", 16005u, 16005u, 25792u, 36983u, 15992u, 15991u),
                new(StepKind.Action, "Saber Dance", 16005u, 16005u, 25792u, 36983u, 15992u, 15991u),
                new(StepKind.Action, "Saber Dance", 16005u, 16005u, 25792u, 36983u, 15992u, 15991u),
            }),
            new(25, "BLM", "Black Mage", "Standard", new OpenerStep[]
            {
                new(StepKind.Action, "Fire 3", 152u, 152u),
                new(StepKind.Action, "High Thunder", 36986u, 36986u),
                new(StepKind.Action, "Swiftcast", 7561u, 7561u),
                new(StepKind.Action, "Amplifier", 25796u, 25796u),
                new(StepKind.Action, "Fire 4", 3577u, 3577u),
                new(StepKind.Potion, "Tincture of Intelligence", PotionIcon),
                new(StepKind.Action, "Ley Lines", 3573u, 3573u),
                new(StepKind.Action, "Fire 4", 3577u, 3577u),
                new(StepKind.Action, "Fire 4", 3577u, 3577u),
                new(StepKind.Action, "Fire 4", 3577u, 3577u),
                new(StepKind.Action, "Fire 4", 3577u, 3577u),
                new(StepKind.Action, "Xenoglossy", 16507u, 16507u),
                new(StepKind.Action, "Manafont", 158u, 158u),
                new(StepKind.Action, "Fire 4", 3577u, 3577u),
                new(StepKind.Action, "Flare Star", 36989u, 36989u),
                new(StepKind.Action, "Fire 4", 3577u, 3577u),
                new(StepKind.Action, "Fire 4", 3577u, 3577u),
                new(StepKind.Action, "High Thunder", 36986u, 36986u),
                new(StepKind.Action, "Fire 4", 3577u, 3577u),
                new(StepKind.Action, "Fire 4", 3577u, 3577u),
                new(StepKind.Action, "Fire 4", 3577u, 3577u),
                new(StepKind.Action, "Fire 4", 3577u, 3577u),
                new(StepKind.Action, "Flare Star", 36989u, 36989u),
                new(StepKind.Action, "Despair", 16505u, 16505u),
                new(StepKind.Action, "Transpose", 149u, 149u),
                new(StepKind.Action, "Triplecast", 7421u, 7421u),
                new(StepKind.Action, "Blizzard 3", 154u, 154u),
                new(StepKind.Action, "Blizzard 4", 3576u, 3576u),
                new(StepKind.Action, "Paradox", 25797u, 25797u),
                new(StepKind.Action, "Transpose", 149u, 149u),
                new(StepKind.Action, "Paradox", 25797u, 25797u),
                new(StepKind.Action, "Fire 3", 152u, 152u),
            }),
            new(27, "SMN", "Summoner", "Standard", new OpenerStep[]
            {
                new(StepKind.Action, "Ruin 3", 3579u, 3579u),
                new(StepKind.Action, "Summon Solar Bahamut", 36992u, 36992u),
                new(StepKind.Potion, "Tincture of Intelligence", PotionIcon),
                new(StepKind.Action, "Umbral Impulse", 36994u, 36994u),
                new(StepKind.Action, "Searing Light", 25801u, 25801u),
                new(StepKind.Action, "Umbral Impulse", 36994u, 36994u),
                new(StepKind.Action, "Umbral Impulse", 36994u, 36994u),
                new(StepKind.Action, "Energy Drain", 16508u, 16508u),
                new(StepKind.Action, "Umbral Impulse", 36994u, 36994u),
                new(StepKind.Action, "Enkindle Solar Bahamut", 36998u, 36998u),
                new(StepKind.Action, "Necrotize", 36990u, 36990u),
                new(StepKind.Action, "Umbral Impulse", 36994u, 36994u),
                new(StepKind.Action, "Sunflare", 36996u, 36996u),
                new(StepKind.Action, "Necrotize", 36990u, 36990u),
                new(StepKind.Action, "Umbral Impulse", 36994u, 36994u),
                new(StepKind.Action, "Searing Flash", 36991u, 36991u),
                new(StepKind.Action, "Summon Titan 2", 25839u, 25839u),
                new(StepKind.Action, "Topaz Rite", 25824u, 25824u),
                new(StepKind.Action, "Mountain Buster", 25836u, 25836u),
                new(StepKind.Action, "Topaz Rite", 25824u, 25824u),
                new(StepKind.Action, "Mountain Buster", 25836u, 25836u),
                new(StepKind.Action, "Topaz Rite", 25824u, 25824u),
                new(StepKind.Action, "Mountain Buster", 25836u, 25836u),
                new(StepKind.Action, "Topaz Rite", 25824u, 25824u),
                new(StepKind.Action, "Mountain Buster", 25836u, 25836u),
                new(StepKind.Action, "Summon Garuda 2", 25840u, 25840u),
                new(StepKind.Action, "Swiftcast", 7561u, 7561u),
                new(StepKind.Action, "Slipstream", 25837u, 25837u),
            }),
            new(35, "RDM", "Red Mage", "Standard", new OpenerStep[]
            {
                new(StepKind.Action, "Jolt 3 / Veraero 3", 37004u, 37004u, 25856u),
                new(StepKind.Action, "Verthunder 3", 25855u, 25855u),
                new(StepKind.Action, "Swiftcast", 7561u, 7561u),
                new(StepKind.Potion, "Tincture of Intelligence", PotionIcon),
                new(StepKind.Action, "Verthunder 3", 25855u, 25855u),
                new(StepKind.Action, "Fleche", 7517u, 7517u),
                new(StepKind.Action, "Acceleration", 7518u, 7518u),
                new(StepKind.Action, "Verthunder 3", 25855u, 25855u),
                new(StepKind.Action, "Embolden", 7520u, 7520u),
                new(StepKind.Action, "Manafication", 7521u, 7521u),
                new(StepKind.Action, "Enchanted Riposte Manafication", 45960u, 45960u),
                new(StepKind.Action, "Contre Sixte", 7519u, 7519u),
                new(StepKind.Action, "Enchanted Zwerchhau Manafication", 45961u, 45961u),
                new(StepKind.Action, "Engagement", 16527u, 16527u),
                new(StepKind.Action, "Enchanted Redoublement Manafication", 45962u, 45962u),
                new(StepKind.Action, "Corpsacorps", 7506u, 7506u),
                new(StepKind.Action, "Verholy", 7526u, 7526u),
                new(StepKind.Action, "Vice Of Thorns", 37005u, 37005u),
                new(StepKind.Action, "Scorch", 16530u, 16530u),
                new(StepKind.Action, "Engagement", 16527u, 16527u),
                new(StepKind.Action, "Corpsacorps", 7506u, 7506u),
                new(StepKind.Action, "Resolution", 25858u, 25858u),
                new(StepKind.Action, "Prefulgence", 37007u, 37007u),
                new(StepKind.Action, "Grand Impact", 37006u, 37006u),
                new(StepKind.Action, "Acceleration", 7518u, 7518u),
                new(StepKind.Action, "Verfire", 7510u, 7510u),
                new(StepKind.Action, "Grand Impact", 37006u, 37006u),
                new(StepKind.Action, "Verthunder 3", 25855u, 25855u),
                new(StepKind.Action, "Fleche", 7517u, 7517u),
                new(StepKind.Action, "Veraero 3", 25856u, 25856u),
                new(StepKind.Action, "Verfire", 7510u, 7510u),
                new(StepKind.Action, "Verthunder 3", 25855u, 25855u),
                new(StepKind.Action, "Verstone", 7511u, 7511u),
                new(StepKind.Action, "Veraero 3", 25856u, 25856u),
                new(StepKind.Action, "Swiftcast", 7561u, 7561u),
                new(StepKind.Action, "Veraero 3", 25856u, 25856u),
                new(StepKind.Action, "Contre Sixte", 7519u, 7519u),
            }),
            new(42, "PCT", "Pictomancer", "2nd Starry Muse", new OpenerStep[]
            {
                new(StepKind.Action, "Rainbow Drip", 34688u, 34688u),
                new(StepKind.Potion, "Tincture of Intelligence", PotionIcon),
                new(StepKind.Action, "Pom Muse", 34670u, 34670u),
                new(StepKind.Action, "Striking Muse", 34674u, 34674u),
                new(StepKind.Action, "Wing Motif", 34665u, 34665u),
                new(StepKind.Action, "Starry Muse", 34675u, 34675u),
                new(StepKind.Action, "Hammer Stamp", 34678u, 34678u),
                new(StepKind.Action, "Subtractive Palette", 34683u, 34683u),
                new(StepKind.Action, "Blizzardin Cyan", 34653u, 34653u),
                new(StepKind.Action, "Blizzardin Cyan", 34653u, 34653u),
                new(StepKind.Action, "Blizzardin Cyan", 34653u, 34653u),
                new(StepKind.Action, "Cometin Black / Holy In White", 34663u, 34663u, 34662u),
                new(StepKind.Action, "Winged Muse", 34671u, 34671u),
                new(StepKind.Action, "Mogofthe Ages", 34676u, 34676u),
                new(StepKind.Action, "Star Prism", 34681u, 34681u),
                new(StepKind.Action, "Hammer Brush", 34679u, 34679u),
                new(StepKind.Action, "Polishing Hammer", 34680u, 34680u),
                new(StepKind.Action, "Rainbow Drip", 34688u, 34688u),
                new(StepKind.Action, "Swiftcast", 7561u, 7561u),
                new(StepKind.Action, "Claw Motif", 34666u, 34666u),
                new(StepKind.Action, "Clawed Muse", 34672u, 34672u),
            }),
            new(22, "DRG", "Dragoon", "fru", "Futures Rewritten", new OpenerStep[]
            {
                new(StepKind.Action, "True Thrust", 75u, 75u),
                new(StepKind.Action, "High Jump", 16478u, 16478u),
                new(StepKind.Action, "Spiral Blow", 36955u, 36955u),
                new(StepKind.Potion, "Tincture of Strength", PotionIcon),
                new(StepKind.Action, "Chaotic Spring", 25772u, 25772u),
                new(StepKind.Action, "Battle Litany", 3557u, 3557u),
                new(StepKind.Action, "Wheeling Thrust", 3556u, 3556u),
                new(StepKind.Action, "Drakesbane", 36952u, 36952u),
                new(StepKind.Action, "Lance Charge", 85u, 85u),
                new(StepKind.Action, "Geirskogul", 3555u, 3555u),
                new(StepKind.Action, "Raiden Thrust", 16479u, 16479u),
                new(StepKind.Action, "Dragonfire Dive", 96u, 96u),
                new(StepKind.Action, "Mirage Dive", 7399u, 7399u),
                new(StepKind.Action, "Lance Barrage", 36954u, 36954u),
                new(StepKind.Action, "Life Surge", 83u, 83u),
                new(StepKind.Action, "Nastrond", 7400u, 7400u),
                new(StepKind.Action, "Heavens Thrust", 25771u, 25771u),
                new(StepKind.Action, "Stardiver", 16480u, 16480u),
                new(StepKind.Action, "Fang And Claw", 3554u, 3554u),
                new(StepKind.Action, "Starcross", 36956u, 36956u),
                new(StepKind.Action, "Life Surge", 83u, 83u),
                new(StepKind.Action, "Drakesbane", 36952u, 36952u),
                new(StepKind.Action, "Rise Of The Dragon", 36953u, 36953u),
                new(StepKind.Action, "Raiden Thrust", 16479u, 16479u),
                new(StepKind.Action, "Wyrmwind Thrust", 25773u, 25773u),
                new(StepKind.Action, "Lance Charge", 85u, 85u),
                new(StepKind.Action, "Heavens Thrust", 25771u, 25771u),
                new(StepKind.Action, "High Jump", 16478u, 16478u),
                new(StepKind.Action, "Mirage Dive", 7399u, 7399u),
                new(StepKind.Action, "Fang And Claw", 3554u, 3554u),
            }),
            new(22, "DRG", "Dragoon", "dmu", "Dancing Mad", new OpenerStep[]
            {
                new(StepKind.Action, "Lance Charge", 85u, 85u),
                new(StepKind.Action, "Battle Litany", 3557u, 3557u),
                new(StepKind.Action, "True Thrust", 75u, 75u),
                new(StepKind.Potion, "Tincture of Strength", PotionIcon),
                new(StepKind.Action, "Geirskogul", 3555u, 3555u),
                new(StepKind.Action, "Spiral Blow", 36955u, 36955u),
                new(StepKind.Action, "High Jump", 16478u, 16478u),
                new(StepKind.Action, "Nastrond", 7400u, 7400u),
                new(StepKind.Action, "Chaotic Spring", 25772u, 25772u),
                new(StepKind.Action, "Dragonfire Dive", 96u, 96u),
                new(StepKind.Action, "Mirage Dive", 7399u, 7399u),
                new(StepKind.Action, "Wheeling Thrust", 3556u, 3556u),
                new(StepKind.Action, "Life Surge", 83u, 83u),
                new(StepKind.Action, "Rise Of The Dragon", 36953u, 36953u),
                new(StepKind.Action, "Drakesbane", 36952u, 36952u),
                new(StepKind.Action, "Stardiver", 16480u, 16480u),
                new(StepKind.Action, "Raiden Thrust", 16479u, 16479u),
                new(StepKind.Action, "Starcross", 36956u, 36956u),
                new(StepKind.Action, "Lance Barrage", 36954u, 36954u),
                new(StepKind.Action, "Life Surge", 83u, 83u),
                new(StepKind.Action, "Heavens Thrust", 25771u, 25771u),
                new(StepKind.Action, "Fang And Claw", 3554u, 3554u),
                new(StepKind.Action, "Drakesbane", 36952u, 36952u),
                new(StepKind.Action, "Raiden Thrust", 16479u, 16479u),
                new(StepKind.Action, "Wyrmwind Thrust", 25773u, 25773u),
            }),
            new(20, "MNK", "Monk", "dmu", "Dancing Mad", new OpenerStep[]
            {
                new(StepKind.Action, "Forbidden Meditation", 36942u, 36942u),
                new(StepKind.Action, "Form Shift", 4262u, 4262u),
                new(StepKind.Action, "Riddle Of Wind", 25766u, 25766u),
                new(StepKind.Action, "Dragon Kick", 74u, 74u),
                new(StepKind.Potion, "Tincture of Strength", PotionIcon),
                new(StepKind.Action, "Brotherhood", 7396u, 7396u),
                new(StepKind.Action, "Riddle Of Fire", 7395u, 7395u),
                new(StepKind.Action, "Fires Reply", 36950u, 36950u),
                new(StepKind.Action, "Perfect Balance", 69u, 69u),
                new(StepKind.Action, "The Forbidden Chakra", 3547u, 3547u),
                new(StepKind.Action, "Winds Reply", 36949u, 36949u),
                new(StepKind.Action, "Leaping Opo", 36945u, 36945u),
                new(StepKind.Action, "Dragon Kick", 74u, 74u),
                new(StepKind.Action, "Leaping Opo", 36945u, 36945u),
                new(StepKind.Action, "Elixir Burst", 36948u, 36948u),
                new(StepKind.Action, "Dragon Kick", 74u, 74u),
                new(StepKind.Action, "Perfect Balance", 69u, 69u),
                new(StepKind.Action, "Leaping Opo", 36945u, 36945u),
                new(StepKind.Action, "Dragon Kick", 74u, 74u),
                new(StepKind.Action, "Leaping Opo", 36945u, 36945u),
                new(StepKind.Action, "Elixir Burst", 36948u, 36948u),
                new(StepKind.Action, "Dragon Kick", 74u, 74u),
            }),
            new(34, "SAM", "Samurai", "fru", "Futures Rewritten", new OpenerStep[]
            {
                new(StepKind.Action, "Meikyo Shisui", 7499u, 7499u),
                new(StepKind.Action, "True North", 7546u, 7546u),
                new(StepKind.Action, "Gekko", 7481u, 7481u),
                new(StepKind.Potion, "Tincture of Strength", PotionIcon),
                new(StepKind.Action, "Kasha", 7482u, 7482u),
                new(StepKind.Action, "Ikishoten", 16482u, 16482u),
                new(StepKind.Action, "Yukikaze", 7480u, 7480u),
                new(StepKind.Action, "Tendo Setsugekka", 36966u, 36966u),
                new(StepKind.Action, "Senei", 16481u, 16481u),
                new(StepKind.Action, "Tendo Kaeshi Setsugekka", 36968u, 36968u),
                new(StepKind.Action, "Zanshin", 36964u, 36964u),
                new(StepKind.Action, "Ogi Namikiri", 25781u, 25781u),
                new(StepKind.Action, "Kaeshi Namikiri", 25782u, 25782u),
                new(StepKind.Action, "Gyofu", 36963u, 36963u),
                new(StepKind.Action, "Yukikaze", 7480u, 7480u),
                new(StepKind.Action, "Meikyo Shisui", 7499u, 7499u),
                new(StepKind.Action, "Gekko", 7481u, 7481u),
                new(StepKind.Action, "Shinten", 7490u, 7490u),
                new(StepKind.Action, "Kasha", 7482u, 7482u),
                new(StepKind.Action, "Shinten", 7490u, 7490u),
                new(StepKind.Action, "Tendo Setsugekka", 36966u, 36966u),
                new(StepKind.Action, "Shoha", 16487u, 16487u),
                new(StepKind.Action, "Tendo Kaeshi Setsugekka", 36968u, 36968u),
                new(StepKind.Action, "Kasha", 7482u, 7482u),
                new(StepKind.Action, "Gyofu", 36963u, 36963u),
                new(StepKind.Action, "Yukikaze", 7480u, 7480u),
            }),
            new(39, "RPR", "Reaper", "dmu", "Dancing Mad", new OpenerStep[]
            {
                new(StepKind.Action, "Soul Slice", 24380u, 24380u),
                new(StepKind.Action, "Arcane Circle", 24405u, 24405u),
                new(StepKind.Action, "Shadow Of Death", 24378u, 24378u),
                new(StepKind.Potion, "Tincture of Strength", PotionIcon),
                new(StepKind.Action, "Gluttony", 24393u, 24393u),
                new(StepKind.Action, "Executioners Gallows / Executioners Gibbet", 36971u, 36971u, 36970u),
                new(StepKind.Action, "Executioners Gibbet / Executioners Gallows", 36970u, 36970u, 36971u),
                new(StepKind.Action, "Plentiful Harvest", 24385u, 24385u),
                new(StepKind.Action, "Enshroud", 24394u, 24394u),
                new(StepKind.Action, "Void Reaping", 24395u, 24395u),
                new(StepKind.Action, "Sacrificium", 36969u, 36969u),
                new(StepKind.Action, "Cross Reaping", 24396u, 24396u),
                new(StepKind.Action, "Lemures Slice", 24399u, 24399u),
                new(StepKind.Action, "Void Reaping", 24395u, 24395u),
                new(StepKind.Action, "Cross Reaping", 24396u, 24396u),
                new(StepKind.Action, "Lemures Slice", 24399u, 24399u),
                new(StepKind.Action, "Communio", 24398u, 24398u),
                new(StepKind.Action, "Perfectio", 36973u, 36973u),
                new(StepKind.Action, "Soul Slice", 24380u, 24380u),
                new(StepKind.Action, "Unveiled Gallows / Unveiled Gibbet", 24391u, 24391u, 24390u),
                new(StepKind.Action, "Gallows / Gibbet", 24383u, 24383u, 24382u),
                new(StepKind.Action, "Shadow Of Death", 24378u, 24378u),
                new(StepKind.Action, "Slice", 24373u, 24373u),
            }),
            new(41, "VPR", "Viper", "fru", "Futures Rewritten", new OpenerStep[]
            {
                new(StepKind.Action, "Vicewinder", 34620u, 34620u),
                new(StepKind.Action, "Serpents Ire", 34647u, 34647u),
                new(StepKind.Potion, "Tincture of Dexterity", PotionIcon),
                new(StepKind.Action, "Swiftskins Coil", 34622u, 34622u),
                new(StepKind.Action, "Twinblood Bite", 34637u, 34637u),
                new(StepKind.Action, "Twinfang Bite", 34636u, 34636u),
                new(StepKind.Action, "Hunters Coil", 34621u, 34621u),
                new(StepKind.Action, "Twinfang Bite", 34636u, 34636u),
                new(StepKind.Action, "Twinblood Bite", 34637u, 34637u),
                new(StepKind.Action, "Reawaken", 34626u, 34626u),
                new(StepKind.Action, "First Generation", 34627u, 34627u),
                new(StepKind.Action, "First Legacy", 34640u, 34640u),
                new(StepKind.Action, "Second Generation", 34628u, 34628u),
                new(StepKind.Action, "Second Legacy", 34641u, 34641u),
                new(StepKind.Action, "Third Generation", 34629u, 34629u),
                new(StepKind.Action, "Third Legacy", 34642u, 34642u),
                new(StepKind.Action, "Fourth Generation", 34630u, 34630u),
                new(StepKind.Action, "Fourth Legacy", 34643u, 34643u),
                new(StepKind.Action, "Ouroboros", 34631u, 34631u),
                new(StepKind.Action, "Uncoiled Fury", 34633u, 34633u),
                new(StepKind.Action, "Uncoiled Twinfang", 34644u, 34644u),
                new(StepKind.Action, "Uncoiled Twinblood", 34645u, 34645u),
                new(StepKind.Action, "Uncoiled Fury", 34633u, 34633u),
                new(StepKind.Action, "Uncoiled Twinfang", 34644u, 34644u),
                new(StepKind.Action, "Uncoiled Twinblood", 34645u, 34645u),
                new(StepKind.Action, "Vicewinder", 34620u, 34620u),
                new(StepKind.Action, "Hunters Coil", 34621u, 34621u),
                new(StepKind.Action, "Twinfang Bite", 34636u, 34636u),
                new(StepKind.Action, "Twinblood Bite", 34637u, 34637u),
                new(StepKind.Action, "Swiftskins Coil", 34622u, 34622u),
                new(StepKind.Action, "Twinblood Bite", 34637u, 34637u),
                new(StepKind.Action, "Twinfang Bite", 34636u, 34636u),
            }),
            new(41, "VPR", "Viper", "dmu", "Dancing Mad", new OpenerStep[]
            {
                new(StepKind.Action, "Vicewinder", 34620u, 34620u),
                new(StepKind.Action, "Serpents Ire", 34647u, 34647u),
                new(StepKind.Action, "Hunters Coil", 34621u, 34621u),
                new(StepKind.Potion, "Tincture of Dexterity", PotionIcon),
                new(StepKind.Action, "Twinfang Bite", 34636u, 34636u),
                new(StepKind.Action, "Twinblood Bite", 34637u, 34637u),
                new(StepKind.Action, "Swiftskins Coil", 34622u, 34622u),
                new(StepKind.Action, "Twinblood Bite", 34637u, 34637u),
                new(StepKind.Action, "Twinfang Bite", 34636u, 34636u),
                new(StepKind.Action, "Reawaken", 34626u, 34626u),
                new(StepKind.Action, "First Generation", 34627u, 34627u),
                new(StepKind.Action, "First Legacy", 34640u, 34640u),
                new(StepKind.Action, "Second Generation", 34628u, 34628u),
                new(StepKind.Action, "Second Legacy", 34641u, 34641u),
                new(StepKind.Action, "Third Generation", 34629u, 34629u),
                new(StepKind.Action, "Third Legacy", 34642u, 34642u),
                new(StepKind.Action, "Fourth Generation", 34630u, 34630u),
                new(StepKind.Action, "Fourth Legacy", 34643u, 34643u),
                new(StepKind.Action, "Ouroboros", 34631u, 34631u),
                new(StepKind.Action, "Uncoiled Fury", 34633u, 34633u),
                new(StepKind.Action, "Uncoiled Twinfang", 34644u, 34644u),
                new(StepKind.Action, "Uncoiled Twinblood", 34645u, 34645u),
                new(StepKind.Action, "Vicewinder", 34620u, 34620u),
                new(StepKind.Action, "Swiftskins Coil / Hunters Coil", 34622u, 34622u, 34621u),
                new(StepKind.Action, "Twinblood Bite / Twinfang Bite", 34637u, 34637u, 34636u),
                new(StepKind.Action, "Twinfang Bite / Twinblood Bite", 34636u, 34636u, 34637u),
                new(StepKind.Action, "Hunters Coil / Swiftskins Coil", 34621u, 34621u, 34622u),
                new(StepKind.Action, "Twinfang Bite / Twinblood Bite", 34636u, 34636u, 34637u),
                new(StepKind.Action, "Twinblood Bite / Twinfang Bite", 34637u, 34637u, 34636u),
                new(StepKind.Action, "Uncoiled Fury", 34633u, 34633u),
                new(StepKind.Action, "Uncoiled Twinfang", 34644u, 34644u),
                new(StepKind.Action, "Uncoiled Twinblood", 34645u, 34645u),
                new(StepKind.Action, "Uncoiled Fury", 34633u, 34633u),
                new(StepKind.Action, "Uncoiled Twinfang", 34644u, 34644u),
                new(StepKind.Action, "Uncoiled Twinblood", 34645u, 34645u),
            }),
        };

        public static JobOpener? ForJob(uint jobId) => ForVariant(jobId, "standard");

        public static JobOpener? ForVariant(uint jobId, string variantId)
        {
            JobOpener? standard = null;
            foreach (var opener in All)
            {
                if (opener.JobId != jobId)
                    continue;
                if (opener.Id == variantId)
                    return opener;
                if (opener.Id == "standard")
                    standard = opener;
            }

            return standard;
        }

        public static bool HasVariant(uint jobId, string variantId)
        {
            foreach (var opener in All)
            {
                if (opener.JobId == jobId && opener.Id == variantId)
                    return true;
            }

            return false;
        }

        public static JobOpener[] Variants(uint jobId)
        {
            var found = new List<JobOpener>();
            foreach (var opener in All)
            {
                if (opener.JobId == jobId)
                    found.Add(opener);
            }

            found.Sort((left, right) => Rank(left.Id).CompareTo(Rank(right.Id)));
            return found.ToArray();
        }

        public static string VariantLabel(JobOpener opener) =>
            opener.Id == "standard" ? "Standard" : opener.Title;

        public static readonly RotationChoice[] Rotations =
        {
            new("standard", "Standard"),
            new("fru", "Futures Rewritten"),
            new("dmu", "Dancing Mad"),
        };

        internal readonly struct RotationChoice
        {
            public RotationChoice(string id, string label)
            {
                Id = id;
                Label = label;
            }

            public string Id { get; }
            public string Label { get; }
        }

        private static int Rank(string id) => id switch
        {
            "standard" => 0,
            "fru" => 1,
            "dmu" => 2,
            _ => 9,
        };

        public static string? SelfCheck()
        {
            var standards = 0;
            var seen = new HashSet<string>();
            foreach (var opener in All)
            {
                if (opener.Id == "standard")
                    standards++;
                if (!seen.Add(opener.Abbreviation + ":" + opener.Id))
                    return "Duplicate opener " + opener.Abbreviation + " " + opener.Id;
                if (opener.Steps.Length < 8)
                    return opener.Abbreviation + " " + opener.Id + " opener is too short.";
                foreach (var step in opener.Steps)
                {
                    if (step.Kind != StepKind.Potion && step.Ids.Length == 0)
                        return opener.Abbreviation + " has a step with no action.";
                    if (step.Name.Length == 0)
                        return opener.Abbreviation + " has a step with no name.";
                }
            }

            if (standards != 21)
                return "Expected one standard opener for each combat job.";

            string[] required =
            {
                "DRG:fru", "DRG:dmu", "MNK:dmu", "SAM:fru", "RPR:dmu", "VPR:fru", "VPR:dmu",
            };
            foreach (var key in required)
            {
                if (!seen.Contains(key))
                    return "Missing ultimate opener " + key;
            }

            return null;
        }
    }
}

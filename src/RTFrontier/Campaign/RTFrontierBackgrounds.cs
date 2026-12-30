namespace RTFrontier.Campaign
{
    /// <summary>
    /// Player backgrounds for RTFrontier. The player is an agent of a Rogue
    /// Trader dynasty rather than a dynasty member or warrant holder, so the
    /// backgrounds follow the tabletop Rogue Trader career options plus the
    /// custom Minor Scion (a minor cousin or by-blow of the dynasty).
    /// The tabletop Rogue Trader career belongs to the NPC patron, not the player.
    /// </summary>
    public static class RTFrontierBackgrounds
    {
        public const string VoidMaster = "RTF_Background_VoidMaster";
        public const string Seneschal = "RTF_Background_Seneschal";
        public const string ArchMilitant = "RTF_Background_ArchMilitant";
        public const string AstropathTranscendent = "RTF_Background_AstropathTranscendent";
        public const string Navigator = "RTF_Background_Navigator";
        public const string Explorator = "RTF_Background_Explorator";
        public const string Missionary = "RTF_Background_Missionary";
        public const string MinorScion = "RTF_Background_MinorScion";

        public static readonly RTFrontierBackgroundDefinition[] All =
        {
            new RTFrontierBackgroundDefinition(
                VoidMaster,
                "Void-Master",
                "Rogue Trader Core (Void-Master)",
                "Shipboard command, void combat, boarding actions, and fleet liaison for the dynasty.",
                isTabletopOption: true,
                isDynastyMember: false),
            new RTFrontierBackgroundDefinition(
                Seneschal,
                "Seneschal",
                "Rogue Trader Core (Seneschal)",
                "Steward, spymaster, quartermaster, and trader managing the dynasty's holdings and secrets.",
                isTabletopOption: true,
                isDynastyMember: false),
            new RTFrontierBackgroundDefinition(
                ArchMilitant,
                "Arch-Militant",
                "Rogue Trader Core (Arch-Militant)",
                "Master-at-arms and bodyguard: personal combat, heavy weapons, and protection of the dynasty's agents.",
                isTabletopOption: true,
                isDynastyMember: false),
            new RTFrontierBackgroundDefinition(
                AstropathTranscendent,
                "Astropath Transcendent",
                "Rogue Trader Core (Astropath Transcendent)",
                "Soul-bound telepath and warp-communications link serving the dynasty's Choir.",
                isTabletopOption: true,
                isDynastyMember: false),
            new RTFrontierBackgroundDefinition(
                Navigator,
                "Navigator",
                "Rogue Trader Core (Navigator)",
                "Warp navigator of the dynasty's house, wielding the Third Eye and Navigator powers.",
                isTabletopOption: true,
                isDynastyMember: false),
            new RTFrontierBackgroundDefinition(
                Explorator,
                "Explorator",
                "Rogue Trader Core (Explorator)",
                "Mechanicus tech-priest attached to the dynasty: Tech-Use, augmetics, salvage, and xenotech.",
                isTabletopOption: true,
                isDynastyMember: false),
            new RTFrontierBackgroundDefinition(
                Missionary,
                "Missionary",
                "Rogue Trader Core (Missionary)",
                "Ecclesiarchy confessor and firebrand: oratory, faith, warp lore, and conversion on the frontier.",
                isTabletopOption: true,
                isDynastyMember: false),
            new RTFrontierBackgroundDefinition(
                MinorScion,
                "Minor Scion",
                "RTFrontier custom (minor cousin or by-blow)",
                "A minor cousin or by-blow of the Rogue Trader dynasty: not the heir and not the warrant holder, but carrying the family name, a modest stipend, social access, and family entanglements.",
                isTabletopOption: false,
                isDynastyMember: true),
        };

        public static string[] AllIds
        {
            get
            {
                var ids = new string[All.Length];
                for (var i = 0; i < All.Length; i++)
                    ids[i] = All[i].Id;
                return ids;
            }
        }
    }

    public sealed class RTFrontierBackgroundDefinition
    {
        public RTFrontierBackgroundDefinition(
            string id,
            string displayName,
            string tabletopSource,
            string summary,
            bool isTabletopOption,
            bool isDynastyMember)
        {
            Id = id;
            DisplayName = displayName;
            NameKey = id + "_Name";
            DescriptionKey = id + "_Description";
            TabletopSource = tabletopSource;
            Summary = summary;
            IsTabletopOption = isTabletopOption;
            IsDynastyMember = isDynastyMember;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public string NameKey { get; }
        public string DescriptionKey { get; }
        public string TabletopSource { get; }
        public string Summary { get; }
        public bool IsTabletopOption { get; }
        public bool IsDynastyMember { get; }
    }
}

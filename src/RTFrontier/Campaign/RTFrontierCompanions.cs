namespace RTFrontier.Campaign
{
    public enum RTFrontierCompanionStatus
    {
        Locked,
        Provisional
    }

    /// <summary>
    /// Companion scope for RTFrontier. Only the T'au Fireblade and Ork Kommando
    /// are locked; the remaining four are provisional candidates that may shift
    /// as the frontier-world campaign is developed.
    /// </summary>
    public static class RTFrontierCompanions
    {
        public const string FirebladeId = "RTF_Companion_Fireblade";
        public const string KommandoId = "RTF_Companion_Kommando";
        public const string SquatProspectorId = "RTF_Companion_SquatProspector";
        public const string TransubstantialInitiateId = "RTF_Companion_TransubstantialInitiate";
        public const string VoxOperatorId = "RTF_Companion_VoxOperator";
        public const string NavyBreacherId = "RTF_Companion_NavyBreacher";

        public static readonly RTFrontierCompanionDefinition[] All =
        {
            new RTFrontierCompanionDefinition(
                FirebladeId,
                "T'au Fireblade",
                RTFrontierCompanionStatus.Locked,
                "Rogue Trader (Fire Warrior)",
                "Mobile mid-range skirmisher with Drone Controller protocols."),
            new RTFrontierCompanionDefinition(
                KommandoId,
                "Ork Kommando",
                RTFrontierCompanionStatus.Locked,
                "Rogue Trader (Freebooter)",
                "Close-quarters ambush flanker with Kunnin'/Brutal balance and Rokkit Pack."),
            new RTFrontierCompanionDefinition(
                SquatProspectorId,
                "Ironhead Squat Prospector",
                RTFrontierCompanionStatus.Provisional,
                "Necromunda (Prospector)",
                "Provisional candidate: heavy armored frontline cover-breaker and armor-stripper."),
            new RTFrontierCompanionDefinition(
                TransubstantialInitiateId,
                "Transubstantial Initiate",
                RTFrontierCompanionStatus.Provisional,
                "Into the Storm (Astropath)",
                "Provisional candidate: blind warp-precognitive Force Sword duelist."),
            new RTFrontierCompanionDefinition(
                VoxOperatorId,
                "Ex-Militarum Vox-Operator",
                RTFrontierCompanionStatus.Provisional,
                "Only War (Vox / Ordnance)",
                "Provisional candidate: backline comms relay and off-map artillery spotter."),
            new RTFrontierCompanionDefinition(
                NavyBreacherId,
                "Imperial Navy Breacher",
                RTFrontierCompanionStatus.Provisional,
                "Kill Team / Rogue Trader (Armsman)",
                "Provisional candidate: defensive shield-wall anchor and shock-maul controller."),
        };

        public static RTFrontierCompanionDefinition[] Locked
        {
            get { return FilterByStatus(RTFrontierCompanionStatus.Locked); }
        }

        public static RTFrontierCompanionDefinition[] Provisional
        {
            get { return FilterByStatus(RTFrontierCompanionStatus.Provisional); }
        }

        private static RTFrontierCompanionDefinition[] FilterByStatus(RTFrontierCompanionStatus status)
        {
            var count = 0;
            for (var i = 0; i < All.Length; i++)
            {
                if (All[i].Status == status)
                    count++;
            }

            var result = new RTFrontierCompanionDefinition[count];
            var index = 0;
            for (var i = 0; i < All.Length; i++)
            {
                if (All[i].Status == status)
                    result[index++] = All[i];
            }
            return result;
        }
    }

    public sealed class RTFrontierCompanionDefinition
    {
        public RTFrontierCompanionDefinition(
            string id,
            string displayName,
            RTFrontierCompanionStatus status,
            string tabletopSource,
            string role)
        {
            Id = id;
            DisplayName = displayName;
            NameKey = id + "_Name";
            DescriptionKey = id + "_Description";
            Status = status;
            TabletopSource = tabletopSource;
            Role = role;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public string NameKey { get; }
        public string DescriptionKey { get; }
        public RTFrontierCompanionStatus Status { get; }
        public string TabletopSource { get; }
        public string Role { get; }
    }
}

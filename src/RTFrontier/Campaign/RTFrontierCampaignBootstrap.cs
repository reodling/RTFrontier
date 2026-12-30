using RTFrontier.Core;

namespace RTFrontier.Campaign
{
    /// <summary>
    /// Hook point for native campaign-selector registration, background card
    /// wiring, etude flags, and the frontier-world hub/mission board described
    /// in the design doc v3 section 1. The player is an agent of a Rogue Trader
    /// dynasty rather than a dynasty member. Intentionally empty in the scaffold
    /// until game assemblies are available.
    /// </summary>
    public static class RTFrontierCampaignBootstrap
    {
        public static void OnLoad()
        {
            RTFrontierLog.Info(
                "Campaign bootstrap: hook point for BlueprintCampaign registration, " +
                RTFrontierBackgrounds.All.Length + " backgrounds and " +
                RTFrontierCompanions.Locked.Length + " locked / " +
                RTFrontierCompanions.Provisional.Length + " provisional companions.");
        }
    }
}

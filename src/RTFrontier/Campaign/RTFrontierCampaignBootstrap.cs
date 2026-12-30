using RTFrontier.Core;

namespace RTFrontier.Campaign
{
    /// <summary>
    /// Hook point for native campaign-selector registration, etude flags, and
    /// the Astrogator/Vox mission map described in the design doc v2 section 1.
    /// Intentionally empty in the scaffold until game assemblies are available.
    /// </summary>
    public static class RTFrontierCampaignBootstrap
    {
        public static void OnLoad()
        {
            RTFrontierLog.Info("Campaign bootstrap: hook point for BlueprintCampaign registration.");
        }
    }
}

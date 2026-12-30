using Kingmaker.Blueprints.Root;
using Kingmaker.Localization;

namespace RTFrontier.Campaign
{
    /// <summary>
    /// Strongly-typed configuration helper for the custom BlueprintCampaign.
    /// The campaign asset itself is data-driven (RTFrontierCampaign.jbp with
    /// TypeId c2a033e22d0c431fa1c6ee6ded847c56); this is the code-side hook for
    /// validating or patching that blueprint once real game assemblies are used.
    /// </summary>
    public static class RTFrontierCampaign
    {
        public static void Configure(BlueprintCampaign campaign)
        {
            if (campaign == null)
                return;

            campaign.name = "RTFrontierCampaign";
            campaign.Title = new LocalizedString { Key = "RTF_Campaign_Title" };
            campaign.Description = new LocalizedString { Key = "RTF_Campaign_Description" };
            campaign.HideInUI = false;
            campaign.HideInRelease = false;
            campaign.IsMainGameContent = false;
            campaign.ToBeContinued = true;
            campaign.ComingSoon = false;
        }
    }
}

using RTFrontier.Campaign;

namespace RTFrontier.Core
{
    public static class RTFrontierMod
    {
        public static void OnLoad()
        {
            RTFrontierLog.Info(
                "Campaign blueprint AssetId=" + RTFrontierCampaignIds.CampaignAssetId +
                ", start area=" + RTFrontierCampaignIds.StartAreaPreset);
            RTFrontierCampaignBootstrap.OnLoad();
        }
    }
}

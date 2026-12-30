namespace RTFrontier.Campaign
{
    /// <summary>
    /// Stable identifiers for the standalone Frontier side campaign.
    /// Keep CampaignAssetId in sync with the .jbp blueprint under
    /// Assets/Modifications/RTFrontier/Blueprints/.
    /// </summary>
    public static class RTFrontierCampaignIds
    {
        public const string UniqueName = "RTFrontier";

        // Matches Assets/Modifications/RTFrontier/Blueprints/RTFrontierCampaign.jbp -> AssetId
        public const string CampaignAssetId = "d3c6c84de10942789eda3bf010a737c5";

        // Kingmaker.Blueprints.Root.BlueprintCampaign TypeId (decompiled game reference)
        public const string CampaignTypeId = "c2a033e22d0c431fa1c6ee6ded847c56";

        public const string StartAreaPreset = "RTF_Prologue_Deck01";
        public const string HubArea = "RTF_Hub_FrontierStation";
    }
}

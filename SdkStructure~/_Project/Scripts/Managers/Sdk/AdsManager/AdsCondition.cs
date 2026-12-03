using Metal;
using Metal.Ads;

public class AdsCondition : IAdsCondition
{
    private int Level => GameServices.Data.Level + 1;

    public int GetInterstitialAdCooldown()
    {
        return SdkServices.RemoteConfig.InterstitialAdCoolDown;
    }

    public bool IsNoAds()
    {
        return false;
    }

    public string BannerAdNetwork()
    {
        return SdkServices.RemoteConfig.BannerAdNetwork;
    }

    public bool IsBannerAdEnabled()
    {
        return SdkServices.RemoteConfig.BannerAdEnabled;
    }

    public bool IsBannerAdEnabledAt(string adPlacement)
    {
        return IsAdEnabledAt(adPlacement, Level);
    }

    public string AppOpenAdNetwork()
    {
        return SdkServices.RemoteConfig.AppOpenAdNetwork;
    }

    public bool IsAppOpenAdEnabled()
    {
        return SdkServices.RemoteConfig.AppOpenAdEnabled;
    }

    public bool IsAppOpenAdEnabledAt(string adPlacement)
    {
        return IsAdEnabledAt(adPlacement, Level);
    }

    public string InterstitialAdNetwork()
    {
        return SdkServices.RemoteConfig.InterstitialAdNetwork;
    }

    public bool IsInterstitialAdEnabled()
    {
        return SdkServices.RemoteConfig.InterstitialAdEnabled;
    }

    public bool IsInterstitialAdEnabledAt(string adPlacement)
    {
        switch (adPlacement)
        {
            case AdPlacement.INTERSTITIAL_AD_CLAIM_COIN_VICTORY:
                bool result = SdkServices.RemoteConfig.TryGetAdConfig(adPlacement, out WinCountAdConfig adConfig);
                return result && adConfig.CanShow(Level - 1);
            default:
                return IsAdEnabledAt(adPlacement, Level);
        }
    }

    public string RewardedAdNetwork()
    {
        return SdkServices.RemoteConfig.RewardedAdNetwork;
    }

    public bool IsRewardedAdEnabled()
    {
        return SdkServices.RemoteConfig.RewardedAdEnabled;
    }

    public bool IsRewardedAdEnabledAt(string adPlacement)
    {
        int lv = adPlacement == AdPlacement.REWARDED_AD_CLAIM_COIN_VICTORY ? Level - 1 : Level;
        return IsAdEnabledAt(adPlacement, lv);
    }

    private bool IsAdEnabledAt(string adPlacement, int level)
    {
        if (SdkServices.RemoteConfig == null) return false;
        bool result = SdkServices.RemoteConfig.TryGetAdConfig(adPlacement, out AdConfig adConfig);
        return result && adConfig.Enabled && level >= adConfig.LevelShow;
    }
}

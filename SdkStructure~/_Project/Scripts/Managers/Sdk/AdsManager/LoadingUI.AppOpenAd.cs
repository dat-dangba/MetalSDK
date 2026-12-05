using System;

public partial class LoadingUI
{
    partial void ShowAppOpenAd(Action onAdClosed, ref bool handled)
    {
#if HAS_METAL_ADS
        handled = true;
        SdkServices.Ads.ShowAppOpenAd(AdPlacement.APP_OPEN_AD_START_GAME, _ => onAdClosed?.Invoke());
#endif
    }
}

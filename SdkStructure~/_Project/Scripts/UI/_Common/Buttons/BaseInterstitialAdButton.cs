using Metal.BaseGame;

public abstract class BaseInterstitialAdButton : BaseButton
{
    protected abstract string InterstitialAdPlacement { get; }

    protected abstract void OnInterstitialAdClosed(bool isShown);

    protected override void OnClick()
    {
        SdkServices.Ads.ShowInterstitialAd(InterstitialAdPlacement, OnInterstitialAdClosed);
    }
}

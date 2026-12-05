using Metal.BaseGame;

public abstract class BaseBannerAdUI : BaseUI
{
    protected abstract string BannerAdPlacement { get; }

    protected virtual float GetTimeDelayShowBannerAd()
    {
        return 1;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        Invoke(nameof(ShowBannerAd), GetTimeDelayShowBannerAd());
    }

    private void ShowBannerAd()
    {
        if (!gameObject.activeInHierarchy)
        {
            return;
        }

        SdkServices.Ads.ShowBannerAd(BannerAdPlacement);
    }

    protected override void Invisible()
    {
        base.Invisible();
        SdkServices.Ads.HideBannerAd();
    }
}

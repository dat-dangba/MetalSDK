using Metal.BaseGame;

public abstract class BaseRewardedAdButton : BaseButton
{
    protected abstract string RewardedAdPlacement { get; }

    protected abstract void OnReceived();

    protected override void OnClick()
    {
        SdkServices.Ads.ShowRewardedAd(RewardedAdPlacement, isShown =>
        {
            if (!isShown)
            {
                //todo: Show toast
            }
        }, isReceived =>
        {
            if (!isReceived)
            {
                //todo: Show toast

                return;
            }

            OnReceived();
        });
    }
}

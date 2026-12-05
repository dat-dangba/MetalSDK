using Metal.BaseGame;
using Teo.AutoReference;
using UnityEngine;
using UnityEngine.UI;

public class LoadingUI : BaseLoading
{
    [SerializeField, GetInChildren, Name("Progress")]
    private Image _progress;

    protected override void LoadingProgress(float progress)
    {
        _progress.fillAmount = progress;
    }

    protected override void LoadingDone()
    {
#if HAS_METAL_ADS
        SdkServices.Ads.ShowAppOpenAd(AdPlacement.APP_OPEN_AD_START_GAME, isShown => { ActivateNextScene(); });
#else
        ActivateNextScene();
#endif
    }

    protected override float LoadingTimeOut => 20;
}

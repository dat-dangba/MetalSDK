using System;
using Metal.BaseGame;
using Teo.AutoReference;
using UnityEngine;
using UnityEngine.UI;

public partial class LoadingUI : BaseLoading
{
    [SerializeField, GetInChildren, Name("Progress")]
    private Image _progress;

    protected override void LoadingProgress(float progress)
    {
        _progress.fillAmount = progress;
    }

    protected override void LoadingDone()
    {
        var handled = false;
        ShowAppOpenAd(ActivateNextScene, ref handled);
        if (!handled) ActivateNextScene();
    }

    protected override float LoadingTimeOut => 20;

    partial void ShowAppOpenAd(Action onAdClosed, ref bool handled);
}

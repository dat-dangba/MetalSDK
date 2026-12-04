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
        ActivateNextScene();
    }

    protected override float LoadingTimeOut => 20;
}

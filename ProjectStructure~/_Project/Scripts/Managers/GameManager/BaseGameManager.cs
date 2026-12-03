using Metal;
using Metal.BaseGame;

public abstract partial class BaseGameManager : BaseMonoBehaviour, IService
{
    private bool _isPlaying;

    /// <summary>
    /// Lý do thua của level hiện tại (gán ở SoftFail, reset ở LevelStart).
    /// </summary>
    protected FailReason FailReason { get; private set; }

    public abstract float GetLevelProgress();

    public virtual void LevelStart()
    {
        _isPlaying = true;
        FailReason = FailReason.None;
        GameServices.Data.LevelAttempt++;
        //todo: LevelStart
        TrackLevelStart();
    }

    public virtual void LevelCompleted()
    {
        _isPlaying = false;
        //todo: LevelCompleted
        TrackLevelCompleted();
        // Reset sau khi gửi event để level_complete báo đúng số lần thử
        GameServices.Data.LevelAttempt = 0;
    }

    public virtual void LevelFailed()
    {
        _isPlaying = false;
        //todo: LevelFailed
        TrackLevelFailed();
    }

    public virtual void BackToHome()
    {
        LevelAbandoned();
    }

    public virtual void Retry()
    {
        LevelAbandoned();
    }

    private void LevelAbandoned()
    {
        if (!_isPlaying) return;
        //todo: LevelAbandoned
        TrackLevelAbandoned();
        _isPlaying = false;
    }

    public virtual void SoftFail(FailReason failReason)
    {
        FailReason = failReason;
        //todo: LevelStep soft_fail
        TrackSoftFail();
    }

    public virtual void Revive()
    {
        //todo: LevelStep revive
        TrackRevive();
    }

    // ---------- Hook analytics (cài đặt ở SdkStructure) ----------

    partial void TrackLevelStart();
    partial void TrackLevelCompleted();
    partial void TrackLevelFailed();
    partial void TrackLevelAbandoned();
    partial void TrackSoftFail();
    partial void TrackRevive();
}

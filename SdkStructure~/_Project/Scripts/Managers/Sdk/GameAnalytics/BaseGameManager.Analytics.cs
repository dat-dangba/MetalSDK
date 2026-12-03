#if HAS_METAL_GAME_ANALYTICS
using Metal;
using Metal.GameAnalytics;

/// <summary>
/// Cài đặt các hook analytics khai báo trong BaseGameManager (ProjectStructure).
/// File này thuộc SdkStructure: game không cài SdkStructure thì các hook bị compiler bỏ qua.
/// </summary>
public abstract partial class BaseGameManager
{
    private const string LEVEL_TYPE = "main";

    partial void TrackLevelStart()
    {
        //todo: LevelStart
        SdkServices.GameAnalytics.TrackLevelStart(WithLevelInfo(new LevelStartEvent()));
    }

    partial void TrackLevelCompleted()
    {
        //todo: LevelCompleted
        SdkServices.GameAnalytics.TrackLevelComplete(WithLevelInfo(new LevelCompletedEvent()));
    }

    partial void TrackLevelFailed()
    {
        //todo: LevelFailed
        LevelFailedEvent levelFailedEvent = WithLevelInfo(new LevelFailedEvent());
        levelFailedEvent.LevelFailReason = FailReason.ToString().ToSnakeCase();
        SdkServices.GameAnalytics.TrackLevelFailed(levelFailedEvent);
    }

    partial void TrackLevelAbandoned()
    {
        //todo: LevelAbandoned
        SdkServices.GameAnalytics.TrackLevelAbandoned(WithLevelInfo(new LevelAbandonedEvent()));
    }

    partial void TrackSoftFail()
    {
        //todo: LevelStep soft_fail
        SdkServices.GameAnalytics.TrackLevelStep(
            WithLevelInfo(new LevelStepEvent { LevelStepName = LevelStepName.soft_fail }));
    }

    partial void TrackRevive()
    {
        //todo: LevelStep revive
        SdkServices.GameAnalytics.TrackLevelStep(
            WithLevelInfo(new LevelStepEvent { LevelStepName = LevelStepName.revive }));
    }

    private T WithLevelInfo<T>(T levelEvent) where T : MetalBaseEvent
    {
        levelEvent.LevelId = GameServices.Data.Level + 1;
        levelEvent.LevelAttempt = GameServices.Data.LevelAttempt;
        levelEvent.LevelProgress = GetLevelProgress();
        levelEvent.LevelType = LEVEL_TYPE;
        return levelEvent;
    }
}
#endif

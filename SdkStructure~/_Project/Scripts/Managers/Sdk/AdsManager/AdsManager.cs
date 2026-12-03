using Metal.Ads;
#if HAS_METAL_GAME_ANALYTICS
using Metal.GameAnalytics;
#endif

public class AdsManager : BaseAdsManager
{
    protected override IAdsCondition Condition { get; } = new AdsCondition();

    protected override void OnAdRevenuePaid(AdRevenuePaidData data)
    {
#if HAS_METAL_GAME_ANALYTICS
        //todo: TrackAdRevenue
        SdkServices.GameAnalytics.TrackAdRevenue(
            new AdRevenueEvent(
                data.Source,
                data.Revenue,
                data.AdRevenueNetwork,
                data.AdRevenueUnit,
                data.AdPlacement,
                data.Currency)
            {
                LevelId = GameServices.Data.Level + 1,
                LevelAttempt = GameServices.Data.LevelAttempt,
                LevelProgress = GameServices.Game.GetLevelProgress(),
                LevelType = "main"
            }
        );
#endif
    }
}

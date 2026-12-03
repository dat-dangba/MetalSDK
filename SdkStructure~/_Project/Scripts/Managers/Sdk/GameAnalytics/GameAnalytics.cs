using Metal.GameAnalytics;

public class GameAnalytics : BaseGameAnalytics
{
    protected override bool IsAdjustEnabled => SdkServices.RemoteConfig.AdjustEnabled;
}

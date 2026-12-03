using Metal;
using Metal.Firebase;

public static class SdkServices
{
    private static FirebaseManager Firebase => ServiceLocator.Sdk.Get<FirebaseManager>();
    public static RemoteConfigData RemoteConfig => Firebase.RemoteConfig.Data;
    public static Analytics FirebaseAnalytics => Firebase.Analytics;

    public static GameAnalytics GameAnalytics => ServiceLocator.Sdk.Get<GameAnalytics>();
    public static AdsManager Ads => ServiceLocator.Sdk.Get<AdsManager>();
    public static IAPManager IAP => ServiceLocator.Sdk.Get<IAPManager>();
}

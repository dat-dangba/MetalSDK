using Metal;
using Metal.BaseGame;

public static class GameServices
{
    public static GameManager Game => ServiceLocator.Game.Get<GameManager>();

    public static SaveManager Save => ServiceLocator.Game.Get<SaveManager>();
    public static DataSave Data => Save.DataSave;

    public static UIManager UI => ServiceLocator.Game.Get<UIManager>();
    public static SoundManager Sound => ServiceLocator.Game.Get<SoundManager>();
    public static VibrateManager Vibrate => ServiceLocator.Game.Get<VibrateManager>();

    public static CurrencyManager Currency => ServiceLocator.Game.Get<CurrencyManager>();
    public static BoosterManager Booster => ServiceLocator.Game.Get<BoosterManager>();
    public static RewardManager Reward => ServiceLocator.Game.Get<RewardManager>();
    public static ShopManager Shop => ServiceLocator.Game.Get<ShopManager>();
    public static LivesManager Lives => ServiceLocator.Game.Get<LivesManager>();
    public static EventManager Event => ServiceLocator.Game.Get<EventManager>();

    public static InternetManager Internet => ServiceLocator.Game.Get<InternetManager>();
    public static NetworkTimeManager NetworkTime => ServiceLocator.Game.Get<NetworkTimeManager>();
}

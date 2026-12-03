using Metal;
using Metal.BaseGame;

public class EventManager : BaseEventManager
{
    protected override INetworkTime NetworkTime => GameServices.NetworkTime;
}

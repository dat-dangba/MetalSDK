using Metal;
using Metal.BaseGame;

public class ReconnectButton : BaseButton
{
    protected override void OnClick()
    {
        GameServices.Internet.Retry();
    }
}

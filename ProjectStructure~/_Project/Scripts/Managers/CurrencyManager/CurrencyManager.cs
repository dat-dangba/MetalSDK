using System.Collections.Generic;
using Metal;
using Metal.BaseGame;

public class CurrencyManager : GameResourceManager<ItemType>
{
    protected override Dictionary<ItemType, SaveValue<int>> Amounts
    {
        get
        {
            return new Dictionary<ItemType, SaveValue<int>>()
            {
                { ItemType.Coin, GameServices.Data.CoinSaveValue }
            };
        }
    }
}

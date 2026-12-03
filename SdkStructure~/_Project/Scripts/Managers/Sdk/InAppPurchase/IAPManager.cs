using Metal.IAP;
using UnityEngine;
#if HAS_METAL_GAME_ANALYTICS
using Metal.GameAnalytics;
#endif

public class IAPManager : BaseIAPManager
{
    protected override byte[] TangleData => null;

    protected override void OnPurchaseProductCompeted(bool success, PurchaseData purchaseData)
    {
#if HAS_METAL_GAME_ANALYTICS
        if (success)
        {
            //todo: TrackInAppPurchase
            SdkServices.GameAnalytics.TrackInAppPurchase(
                new InAppPurchaseEvent(
                    (double)purchaseData.LocalizedPrice,
                    purchaseData.IsoCurrencyCode,
                    purchaseData.Token
                )
                {
                    LevelId = GameServices.Data.Level + 1,
                    LevelAttempt = GameServices.Data.LevelAttempt,
                    LevelProgress = GameServices.Game.GetLevelProgress(),
                    LevelType = "main",
                    IapPlacement = purchaseData.Placement,
                    IapProductId = purchaseData.Id,
                    IapOrderId = purchaseData.OrderId,
                    IapTransactionId = purchaseData.TransactionId
                }
            );
        }
#endif
    }

    /// <summary>
    /// Cộng vật phẩm cho giao dịch đã thanh toán nhưng chưa nhận (app bị kill khi đang mua, Ask to Buy...).
    /// BaseIAPManager tự gọi sau MetalApplication.OnGameLoadingCompleted (save đã load).
    /// Lưu ý: purchaseData.Id là id trên store (iOS có tiền tố Application.identifier + ".").
    /// </summary>
    /// <returns>true khi đã cộng vật phẩm (order được confirm), false để giữ order cho lần mở app sau</returns>
    protected override bool GrantUnprocessedPurchase(PurchaseData purchaseData)
    {
        ProductSo product = GetProductData<ProductSo>(purchaseData.Id);
        if (product == null)
        {
            Debug.LogError($"[IAPManager] Không tìm thấy ProductSo cho {purchaseData.Id} trong InAppPurchase.asset");
            return false;
        }

        if (product.RewardDatas is { Count: > 0 })
        {
            GameServices.Reward.Receive(product.RewardDatas);
        }

        return true;
    }
}

using Metal;
using Metal.BaseGame;
using Teo.AutoReference;
using UnityEngine;

public abstract class BaseIAPButton : BaseButton
{
    [SerializeField, GetInParent] private BaseUI _baseUI;
    [SerializeField] private ProductSo _productSo;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        _productSo = LoadAssetAtPath<ProductSo>(ProductSoPath);
    }

    protected abstract string ProductSoPath { get; }

    protected abstract void OnPurchaseSuccess();

    protected override void OnClick()
    {
        SdkServices.IAP.PurchaseProduct(_productSo.ProductId, GetIAPPlacement(), isSuccessful =>
        {
            if (!isSuccessful)
            {
                //todo: show ui purchase failed

                OnPurchaseFailed();
                return;
            }

            OnPurchaseSuccess();
        });
    }

    protected virtual void OnPurchaseFailed()
    {
    }

    private string GetIAPPlacement()
    {
        return $"{_baseUI.gameObject.name}_{gameObject.name}_{_productSo.ProductId}".ToSnakeCase();
    }
}

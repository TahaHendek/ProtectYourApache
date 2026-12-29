using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemSlotUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ShopItemDataSO itemData;
    [SerializeField] private CurrencyManager currencyManager;

    [Header("UI components")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private Button buyButton;

    [Header("Visibility")]
    [SerializeField] private string priceFormat = "{0:0} $";
    [SerializeField] private Color affordablePriceColor = Color.white;
    [SerializeField] private Color unaffordablePriceColor = new Color(0.95f, 0.35f, 0.35f);

    public ShopItemDataSO ItemData => itemData;

    public event Action<ShopItemDataSO> OnPurchaseRequested;
    
    private bool _isSubscribed;

    private void OnEnable() {
        if (buyButton != null)
        {
            buyButton.onClick.AddListener(HandleBuyClicked);
        }

        RefreshVisuals();
        SubscribeToCurrency();
    }

    private void OnDisable() {
        if (buyButton != null)
        {
            buyButton.onClick.RemoveListener(HandleBuyClicked);
        }

        UnsubscribeFromCurrency();
    }

    public void Setup(ShopItemDataSO newData, CurrencyManager newCurrencyManager)
    {
        UnsubscribeFromCurrency();

        itemData = newData;
        currencyManager = newCurrencyManager;

        RefreshVisuals();

        if (isActiveAndEnabled)
        {
            SubscribeToCurrency();
        }
    }

    private void RefreshVisuals()
    {
        if (itemData == null)
        {
            return;
        }

        if (iconImage != null)
        {
            iconImage.sprite = itemData.Icon;
            iconImage.enabled = itemData.Icon != null;
        }

        if (priceText != null)
        {
            priceText.SetText(priceFormat, itemData.Price);
        }
    }

    private void SubscribeToCurrency()
    {
        if (_isSubscribed || currencyManager == null)
        {
            return;
        }

        currencyManager.OnMoneyChanged += HandleMoneyChanged;
        _isSubscribed = true;
        HandleMoneyChanged(currencyManager.CurrentMoney);
    }

    private void UnsubscribeFromCurrency()
    {
        if (!_isSubscribed || currencyManager == null)
        {
            return;
        }

        currencyManager.OnMoneyChanged -= HandleMoneyChanged;
        _isSubscribed = false;
    }

    private void HandleMoneyChanged(int currentMoney)
    {
        if (itemData == null)
        {
            return;
        }

        bool canAfford = currencyManager != null && currencyManager.CanAfford(itemData.Price);

        if (buyButton != null)
        {
            buyButton.interactable = canAfford;
        }

        if (priceText != null)
        {
            priceText.color = canAfford ? affordablePriceColor : unaffordablePriceColor;
        }
    }

    private void HandleBuyClicked()
    {
        if (itemData == null || currencyManager == null)
        {
            return;
        }

        if (!currencyManager.CanAfford(itemData.Price))
        {
            return;
        }

        OnPurchaseRequested?.Invoke(itemData);
    }
}

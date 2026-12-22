using System;
using TMPro;
using UnityEngine;

public class CurrencyUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CurrencyManager currencyManager;
    [SerializeField] private TextMeshProUGUI moneyText;

    [Header("Format")]
    [Tooltip("{0:0} değerini ondalıksız yazar")]
    [SerializeField] private string textFormat = "{0:0} $";

    private void Awake() {
        if (currencyManager == null || moneyText == null)
        {
            Debug.LogError($"{nameof(CurrencyUI)}: Referanslar atanmamış!", this);
            enabled = false;
        }
    }

    private void OnEnable() {
        if (currencyManager == null)
        {
            return;
        }

        currencyManager.OnMoneyChanged += HandleMoneyChanged;
        HandleMoneyChanged(currencyManager.CurrentMoney);
    }

    private void OnDisable() {
        if (currencyManager == null)
        {
            return;
        }

        currencyManager.OnMoneyChanged -= HandleMoneyChanged;
    }

    private void HandleMoneyChanged(int currentMoney)
    {
        moneyText.SetText(textFormat, currentMoney);
    }
}

using System;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    [Header("Starting Settings")]
    [Min(0)]
    [SerializeField] private int startingMoney = 0;

    public int CurrentMoney {get; private set;}

    public event Action<int> OnMoneyChanged;

    private void Awake() {
        CurrentMoney = startingMoney;
    }

    private void Start() {
        OnMoneyChanged?.Invoke(CurrentMoney);
    }

    public void AddMoney(int amount)
    {
        if (amount < 0)
        {
            return;
        }

        CurrentMoney += amount;
        OnMoneyChanged?.Invoke(CurrentMoney);
    }

    public bool CanAfford(int cost)
    {
        return cost >=0 && CurrentMoney >= cost;
    }

    public bool TrySpendMoney(int cost)
    {
        if (!CanAfford(cost))
        {
            return false;
        }

        CurrentMoney -= cost;
        OnMoneyChanged?.Invoke(CurrentMoney);
        return true;
    }
}

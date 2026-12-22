using UnityEngine;

[CreateAssetMenu(fileName = "NewShopItemData", menuName = "Protect Your Apache/Shop Item Data")]
public class ShopItemDataSO : ScriptableObject
{
    [SerializeField] private string itemName = "Barricade";
    [SerializeField] private Sprite icon;

    [Min(0)]
    [SerializeField] private int price = 50;

    public string ItemName => itemName;
    public Sprite Icon => icon;
    public int Price => price;
}

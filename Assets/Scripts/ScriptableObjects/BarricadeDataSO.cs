using UnityEngine;

[CreateAssetMenu(fileName = "NewBarricadeData", menuName = "Protect Your Apache/Barricade Data")]
public class BarricadeDataSO : ScriptableObject
{
    [Header("References")]
    [SerializeField] private string barricadeName = "Barricade";
    [SerializeField] private ShopItemDataSO shopItem;
    [SerializeField] private BarricadeHealth prefab;

    [Header("Health Settings")]
    [Min(1f)]
    [SerializeField] private float maxHealth = 150f;

    [Header("Placement & Rotation Settings")]
    [Tooltip("Q/E tuşlarına basıldığında Y eksenindeki dönüş açısı")]
    [Range(5f, 180f)]
    [SerializeField] private float rotationStep = 45f;

    [Tooltip("Yerleştirmeden önce çakışma kontrolü yapılacak kutunun boyutları")]
    [SerializeField] private Vector3 placementCheckSize = new Vector3(2.2f, 1.1f, 0.7f);

    [Tooltip("Kutunun zemine değip boş alanda kırmızı yanmaması için yerel merkez kaydırması")]
    [SerializeField] private Vector3 placementCheckCenter = new Vector3(0f, 0.65f, 0f);

    [Tooltip("Yerleştirme anındaki ince dikey yükseklik düzeltmesi")]
    [SerializeField] private float placementYOffset = 0f;

    public string BarricadeName => barricadeName;
    public ShopItemDataSO ShopItem => shopItem;
    public BarricadeHealth Prefab => prefab;
    public float MaxHealth => maxHealth;
    public float RotationStep => rotationStep;
    public Vector3 PlacementCheckSize => placementCheckSize;
    public Vector3 PlacementCheckCenter => placementCheckCenter;
    public float PlacementYOffset => placementYOffset;
}

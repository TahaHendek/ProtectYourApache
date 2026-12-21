using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "Protect Your Apache/Weapon Data")]
public class WeaponDataSO : ScriptableObject
{
    [Header("Info")]
    [SerializeField] private string weaponName = "M249";
    [SerializeField] private FireMod fireMod = FireMod.Auto;

    [Header("Fire & Damage Settings")]
    [Min(0f)]
    [SerializeField] private float damage = 15f;

    [Tooltip("Saniyede atılan mermi sayısı")]
    [Min(0.1f)]
    [SerializeField] private float fireRate = 10f;

    [Tooltip("Her tetiklemede çıkan mermi sayısı")]
    [Min(1f)]
    [SerializeField] private int projectilesPerShot = 1;

    [Tooltip("Toplam yatay saçılma açısı")]
    [Range(0f, 45f)]
    [SerializeField] private float spreadAngle = 4f;

    [Header("Projectile Settings")]
    [SerializeField] private Projectile projectilePrefab;

    [Min(1f)]
    [SerializeField] private float projectileSpeed = 40f;

    [Min(0.1f)]
    [SerializeField] private float projectileLifeTime = 2f;

    [Tooltip("0 ise raycast, 0 dan büyük ise spherecast yapar")]
    [Min(0f)]
    [SerializeField] private float projectileRadius = 0.08f;

    [Tooltip("Merminin çarpacağı katmanlar")]
    [SerializeField] private LayerMask hitLayers;

    [Header("Object Pool Settings")]
    [Min(1f)]
    [SerializeField] private int initialPoolSize = 40;

    [Min(1)]
    [SerializeField] private int maxPoolSize = 100;

    public string WeaponName => weaponName;
    public FireMod FireMod => fireMod;
    public float Damage => damage;
    public float FireRate => fireRate;
    public int ProjectilesPerShot => projectilesPerShot;
    public float SpreadAngle => spreadAngle;
    public Projectile ProjectilePrefab => projectilePrefab;
    public float ProjectileSpeed => projectileSpeed;
    public float ProjectileLifeTime => projectileLifeTime;
    public float ProjectileRadius => projectileRadius;
    public LayerMask HitLayers => hitLayers;
    public int InitialPoolSize => initialPoolSize;
    public int MaxPoolSize => maxPoolSize;
}

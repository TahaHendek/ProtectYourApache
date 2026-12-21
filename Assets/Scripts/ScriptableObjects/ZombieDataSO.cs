using UnityEngine;

[CreateAssetMenu(fileName = "NewZombieData", menuName = "Protect Your Apache/Zombie Data")]
public class ZombieDataSO : ScriptableObject
{
    [Header("Info")]
    [SerializeField] private string zombieName = "Basic Zombie";
    [SerializeField] private ZombieController prefab;

    [Header("Health & Reward")]
    [Min(1f)]
    [SerializeField] private float maxHealth = 45f;

    [Min(0)]
    [SerializeField] private int rewardMoney = 25;

    [Header("NavMeshAgent Settings")]
    [Min(0.1f)]
    [SerializeField] private float moveSpeed = 2.5f;

    [Min(60f)]
    [SerializeField] private float angularSpeed = 360f;

    [Min(1f)]
    [SerializeField] private float acceleration = 12f;

    [Header("Attack & Death Settings")]
    [Min(0.1f)]
    [SerializeField] private float attackDamage = 10f;

    [Tooltip("Helikopterin dış tarafından saldırıya başlanacak mesafe")]
    [Min(0.5f)]
    [SerializeField] private float attackRange = 1.8f;

    [Min(0.1f)]
    [SerializeField] private float attackCooldown = 1.2f;

    [Tooltip("Ölüm animasyonunun oynayıp zombinin havuza dönmesi için bekleme süresi")]
    [Min(0f)]
    [SerializeField] private float deathDespawnDelay = 2f;

    [Header("Object Pool Settings")]
    [Min(1)]
    [SerializeField] private int initialPoolSize = 20;

    [Min(1)]
    [SerializeField] private int maxPoolSize = 80;

    public string ZombieName => zombieName;
    public ZombieController Prefab => prefab;
    public float MaxHealth => maxHealth;
    public int RewardMoney => rewardMoney;
    public float MoveSpeed => moveSpeed;
    public float AngularSpeed => angularSpeed;
    public float Acceleration => acceleration;
    public float AttackDamage => attackDamage;
    public float AttackRange => attackRange;
    public float AttackCooldown => attackCooldown;
    public float DeathDespawnDelay => deathDespawnDelay;
    public int InitialPoolsize => initialPoolSize;
    public int MaxPoolSize => maxPoolSize;
}

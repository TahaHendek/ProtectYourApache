using System;
using UnityEngine;
using UnityEngine.AI;

public class BarricadeHealth : MonoBehaviour, IHealth, IZombieTarget
{
    [Header("References")]
    [SerializeField] private Collider targetCollider;
    [SerializeField] private NavMeshObstacle navMeshObstacle;

    [Header("Health Settings")]
    [Min(1f)]
    [SerializeField] private float maxHealth = 150f;

    public Vector3 Position => transform.position;
    public float CurrentHealth {get; private set;}
    public float MaxHealth => maxHealth;
    public bool IsDestroyed {get; private set;}

    public event Action<float, float> OnHealthChanged;
    public event Action OnDestroyed;

    private void Awake() {
        if (targetCollider == null)
        {
            targetCollider = GetComponentInChildren<Collider>();
        }

        if (navMeshObstacle == null)
        {
            navMeshObstacle = GetComponentInChildren<NavMeshObstacle>();
        }

        CurrentHealth = maxHealth;
        IsDestroyed = false;
    }

    private void Start() {
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void Initialize(float initialMaxHealth)
    {
        maxHealth = Mathf.Max(1f, initialMaxHealth);

        CurrentHealth = maxHealth;
        IsDestroyed = false;

        if (targetCollider != null)
        {
            targetCollider.enabled = true;
        }

        if (navMeshObstacle != null)
        {
            navMeshObstacle.enabled = true;
            navMeshObstacle.carving = true;
        }

        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void ApplyDamage(float amount)
    {
        if (IsDestroyed || amount <= 0f)
        {
            return;
        }

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (CurrentHealth <= 0f)
        {
            BreakBarricade();
        }
    }

    public Vector3 GetClosestPoint(Vector3 fromPosition)
    {
        if (targetCollider == null)
        {
            return transform.position;
        }

        if (targetCollider is MeshCollider meshCollider && !meshCollider.convex)
        {
            return transform.position;
        }

        return targetCollider.ClosestPoint(fromPosition);
    }

    private void BreakBarricade()
    {
        if (IsDestroyed)
        {
            return;
        }

        IsDestroyed = true;

        if (targetCollider != null)
        {
            targetCollider.enabled = false;
        }

        if (navMeshObstacle != null)
        {
            navMeshObstacle.enabled = false;
        }

        OnDestroyed?.Invoke();
        Destroy(gameObject);
        Debug.Log("Barikat yok edildi");
    }
}

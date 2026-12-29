using System;
using UnityEngine;

public class ApacheHealth : MonoBehaviour, IHealth, IZombieTarget
{
    [Header("Healht Settings")]
    [Min(1f)]
    [SerializeField] private float maxHealth = 500f;

    [Header("Hedef Sınırı")]
    [Tooltip("Zombilerin helikopterin merkezine değil dış kenarlarına kadar yürümesi için box collider atayın")]
    [SerializeField] private Collider targetCollider;

    public float CurrentHealth {get; private set;}
    public float MaxHealth => maxHealth;
    public bool IsDestroyed {get; private set;}
    public Vector3 Position => transform.position;

    public event Action<float, float> OnHealthChanged;
    public event Action OnDestroyed;

    private void Awake() {
        if (targetCollider == null)
        {
            targetCollider = GetComponentInChildren<Collider>();
        }

        CurrentHealth = maxHealth;
        IsDestroyed = false;
    }

    private void Start() {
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
            IsDestroyed = true;
            Debug.Log("APACHE PATLADI!!!");
            OnDestroyed?.Invoke();
            Destroy(gameObject);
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
}

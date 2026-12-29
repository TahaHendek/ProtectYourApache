using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ZombieController : MonoBehaviour, IDamageable, IHealth
{
    [Header("References")]
    [Tooltip("Boş bırakılırsa alt objelerdeki ilk collider otomatik bulunur")]
    [SerializeField] private Collider hitCollider;

    [Header("Performance Settings")]
    [Tooltip("Her karede yol hesaplamak yerine bu saniye aralığında SetDestination çağrılır")]
    [Min(0.05f)]
    [SerializeField] private float destinationUpdateInterval = 0.25f;

    [Header("Target Settings")]
    [SerializeField] private LayerMask barricadeLayers;

    [Min(0.5f)]
    [SerializeField] private float barricadeDetectRadius = 3f;

    [Min(0.05f)]
    [SerializeField] private float targetScanInterval = 0.35f;

    public ZombieState CurrentState {get; private set;}
    public float CurrentHealth => _currentHealth;
    public float MaxHealth => _maxHealth;

    private static readonly Collider[] _targetBuffer = new Collider[8];

    public event Action<float, float> OnHealthChanged;
    public event Action OnSpawned;
    public event Action OnAttacked;
    public event Action OnDied;

    private NavMeshAgent _agent;
    private IZombieTarget _primaryTarget;
    private IZombieTarget _currentTarget;
    private Action<ZombieController> _onReturnToPool;
    private Action<int> _onKilledWithReward;

    private float _currentHealth;
    private float _maxHealth;
    private float _attackDamage;
    private float _attackRangeSqr;
    private float _attackCooldown;
    private float _deathDespawnDelay;
    private int _rewardMoney;
    private float _targetScanTimer;

    private float _attackTimer;
    private float _destinationUpdateTimer;
    private float _deathTimer;
    private bool _isReturning;

    private void Awake() {
        EnsureReferences();
    }

    private void Update() {
        if (CurrentState == ZombieState.Dead)
        {
            if (_isReturning)
            {
                return;
            }

            _deathTimer -= Time.deltaTime;

            if (_deathTimer <= 0f)
            {
                ReturnToPool();
            }

            return;
        }

        if (!IsTargetValid(_primaryTarget))
        {
            StopAgent();
            return;
        }

        if (!IsTargetValid(_currentTarget))
        {
            _currentTarget = _primaryTarget;
            _destinationUpdateTimer = 0f;
        }

        _targetScanTimer -= Time.deltaTime;

        if (_targetScanTimer <= 0f)
        {
            IZombieTarget bestTarget = FindBestTarget();

            if (bestTarget != null && bestTarget != _currentTarget)
            {
                _currentTarget = bestTarget;
                _destinationUpdateTimer = 0f;
            }

            _targetScanTimer = targetScanInterval;
        }

        Vector3 targetPoint = _currentTarget.GetClosestPoint(transform.position);

        if (IsWithinAttackRange(targetPoint))
        {
            if (CurrentState != ZombieState.Attacking)
            {
                CurrentState = ZombieState.Attacking;
                StopAgent();
                _attackTimer = 0f;
            }

            HandleAttacking(targetPoint);
        }
        else
        {
            if (CurrentState != ZombieState.Chasing)
            {
                CurrentState = ZombieState.Chasing;
                _destinationUpdateTimer = 0f;
            }

            HandleChasing(targetPoint);
        }
    }

    public void Initialize(Action<ZombieController> onReturnToPool, Action<int> onKilledWithReward)
    {
        _onReturnToPool = onReturnToPool;
        _onKilledWithReward = onKilledWithReward;
        EnsureReferences();
    }

    public void Spawn(Vector3 position, Quaternion rotation, ZombieDataSO data, IZombieTarget target)
    {
        _primaryTarget = target;
        _currentTarget = target;
        _maxHealth = data.MaxHealth;
        _currentHealth = data.MaxHealth;
        _attackDamage = data.AttackDamage;
        _attackRangeSqr = data.AttackRange * data.AttackRange;
        _attackCooldown = data.AttackCooldown;
        _deathDespawnDelay = data.DeathDespawnDelay;
        _rewardMoney = data.RewardMoney;

        _targetScanTimer = UnityEngine.Random.Range(0f, targetScanInterval);
        _attackTimer = 0f;
        _destinationUpdateTimer = 0f;
        _deathTimer = 0f;
        _isReturning = false;

        CurrentState = ZombieState.Chasing;

        if (hitCollider != null)
        {
            hitCollider.enabled = true;
        }

        transform.SetPositionAndRotation(position, rotation);

        _agent.enabled = true;
        _agent.speed = data.MoveSpeed;
        _agent.angularSpeed = data.AngularSpeed;
        _agent.acceleration = data.Acceleration;
        _agent.stoppingDistance = Mathf.Max(0.1f, data.AttackRange * 0.75f);

        if (_agent.isOnNavMesh)
        {
            _agent.Warp(position);
            _agent.isStopped = false;
            UpdateDestination(_currentTarget.GetClosestPoint(transform.position));
        }

        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
        OnSpawned?.Invoke();
    }

    public void Deactivate()
    {
        if (_agent == null)
        {
            return;
        }

        if (_agent.isOnNavMesh)
        {
            _agent.isStopped = true;
            _agent.ResetPath();
        }

        _agent.enabled = false;
        _primaryTarget = null;
        _currentTarget = null;
    }

    public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (CurrentState == ZombieState.Dead || amount <= 0f)
        {
            return;
        }

        _currentHealth = Mathf.Max(0f, _currentHealth - amount);
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

        if (_currentHealth <= 0f)
        {
            Die();
        }
    }

    private void HandleChasing(Vector3 targetPoint)
    {
        _destinationUpdateTimer -= Time.deltaTime;

        if (_destinationUpdateTimer <= 0f)
        {
            UpdateDestination(targetPoint);
            _destinationUpdateTimer = destinationUpdateInterval;
        }
    }

    private void HandleAttacking(Vector3 targetPoint)
    {
        FaceTarget(targetPoint);

        _attackTimer -= Time.deltaTime;

        if (_attackTimer <= 0f)
        {
            if(IsTargetValid(_currentTarget))
            {
                _currentTarget.ApplyDamage(_attackDamage);
                OnAttacked?.Invoke();
                _attackTimer = _attackCooldown;
            }
        }
    }

    private void UpdateDestination(Vector3 targetPoint)
    {
        if (!_agent.isOnNavMesh)
        {
            return;
        }

        _agent.isStopped = false;
        _agent.SetDestination(targetPoint);
    }

    private void StopAgent()
    {
        if (!_agent.isOnNavMesh)
        {
            return;
        }

        _agent.isStopped = true;
        _agent.ResetPath();
    }

    private bool IsWithinAttackRange(Vector3 targetPoint)
    {
        return GetPlanarDistanceSqr(targetPoint) <= _attackRangeSqr;
    }

    private void FaceTarget(Vector3 targetPoint)
    {
        Vector3 direction = targetPoint - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.001f)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _agent.angularSpeed * Time.deltaTime);
    }

    private void Die()
    {
        if (CurrentState == ZombieState.Dead)
        {
            return;
        }

        CurrentState = ZombieState.Dead;
        StopAgent();

        if (hitCollider != null)
        {
            hitCollider.enabled = false;
        }

        OnDied?.Invoke();
        _onKilledWithReward?.Invoke(_rewardMoney);

        _deathTimer = _deathDespawnDelay;

        if (_deathTimer <= 0f)
        {
            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        if (_isReturning)
        {
            return;
        }

        _isReturning = true;
        _onReturnToPool?.Invoke(this);
    }

    private void EnsureReferences()
    {
        if (_agent == null)
        {
            _agent = GetComponent<NavMeshAgent>();
            _agent.enabled = false;
        }

        if (hitCollider == null)
        {
            hitCollider = GetComponentInChildren<Collider>();
        }
    }

    private IZombieTarget FindBestTarget()
    {
        if (!IsTargetValid(_primaryTarget))
        {
            return null;
        }

        float primaryDistSqr = GetPlanarDistanceSqr(_primaryTarget.GetClosestPoint(transform.position));
        IZombieTarget bestTarget = _primaryTarget;
        float bestDistSqr = primaryDistSqr;

        int hitCount = Physics.OverlapSphereNonAlloc(transform.position, barricadeDetectRadius, _targetBuffer, barricadeLayers, QueryTriggerInteraction.Ignore);

        for(int i = 0; i < hitCount; i++)
        {
            IZombieTarget candidate = _targetBuffer[i].GetComponentInParent<IZombieTarget>();

            if (!IsTargetValid(candidate) || candidate == _primaryTarget)
            {
                continue;
            }

            float distance = GetPlanarDistanceSqr(candidate.GetClosestPoint(transform.position));

            if (distance < bestDistSqr)
            {
                bestTarget = candidate;
                bestDistSqr = distance;
            }
        }

        return bestTarget;
    }

    private static bool IsTargetValid(IZombieTarget zombieTarget)
    {
        return zombieTarget != null && !zombieTarget.IsDestroyed;
    }

    private float GetPlanarDistanceSqr(Vector3 targetPoint)
    {
        Vector3 toTarget = targetPoint - transform.position;
        toTarget.y = 0f;
        return toTarget.sqrMagnitude;
    }
}
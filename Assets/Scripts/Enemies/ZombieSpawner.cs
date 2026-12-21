using System;
using UnityEngine;
using UnityEngine.AI;

public class ZombieSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ZombieDataSO zombieData;
    [SerializeField] private ApacheHealth apacheTarget;
    [SerializeField] private CurrencyManager currencyManager;
    [SerializeField] private Transform[] spawnPoints;

    [Header("Spawn Settings")]
    [Min(0.1f)]
    [SerializeField] private float spawnInterval = 2f;

    [Min(1)]
    [SerializeField] private int maxAliveZombies = 20;

    [Tooltip("Spawn noktası tam NavMash üstünde değilse etrafta aranacak yarıçap")]
    [Min(0.5f)]
    [SerializeField] private float navMashSampleRadius = 2.5f;

    [SerializeField] private bool spawnOnStart = true;

    private ZombiePool _pool;
    private Action<int> _killedCallback;
    private float _spawnTimer;
    private int _aliveCount;

    private void Awake() {
        _killedCallback = HandleZombieKilled;
    }

    private void Start() {
        if (zombieData == null || zombieData.Prefab == null)
        {
            Debug.LogError($"{nameof(ZombieSpawner)}: ZombieData veya Prefab atanmamış", this);
            enabled = false;
            return;
        }

        if (apacheTarget == null)
        {
            Debug.LogError($"{nameof(ZombieSpawner)}: ApacheTarget atanmamış", this);
            enabled = false;
            return;
        }

        _pool = new ZombiePool(zombieData.Prefab, zombieData.InitialPoolsize, zombieData.MaxPoolSize, _killedCallback);

        _spawnTimer = spawnOnStart ? 0f : spawnInterval;
    }

    private void Update() {
        if (apacheTarget == null || apacheTarget.IsDestroyed)
        {
            return;
        }

        if (_aliveCount >= maxAliveZombies)
        {
            return;
        }

        _spawnTimer -= Time.deltaTime;

        if (_spawnTimer <= 0f)
        {
            TrySpawnZombie();
            _spawnTimer = spawnInterval;
        }
    }

    private void OnDestroy() {
        _pool.Dispose();
    }

    private void TrySpawnZombie()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            return;
        }

        Transform chosenPoint = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];

        if (chosenPoint == null)
        {
            return;
        }

        if (!NavMesh.SamplePosition(chosenPoint.position, out NavMeshHit navHit, navMashSampleRadius, NavMesh.AllAreas))
        {
            Debug.LogError($"{nameof(ZombieSpawner)}: '{chosenPoint.name}' yakında geçerli NavMesh bulunamadı", chosenPoint);
            return;
        }

        ZombieController zombie = _pool.Get();
        _aliveCount++;

        Vector3 lookDir = apacheTarget.transform.position - navHit.position;
        lookDir.y = 0f;
        Quaternion spawnRotation = lookDir.sqrMagnitude > 0.001f ? Quaternion.LookRotation(lookDir) : chosenPoint.rotation;

        zombie.Spawn(navHit.position, spawnRotation, zombieData, apacheTarget);
    }

    private void HandleZombieKilled(int reward)
    {
        _aliveCount = Mathf.Max(0, _aliveCount - 1);

        if (currencyManager != null)
        {
            currencyManager.AddMoney(reward);
        }
    }
    
    private void OnDrawGizmos() {
        if (spawnPoints == null)
        {
            return;
        }

        Gizmos.color = Color.red;

        for(int i = 0; i < spawnPoints.Length; i++)
        {
            if (spawnPoints[i] != null)
            {
                Gizmos.DrawWireSphere(spawnPoints[i].position, 0.5f);
            }
        }
    }
}

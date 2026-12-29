using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ZombiePool : IDisposable
{
    private readonly ZombieController _prefab;
    private readonly Transform _container;
    private readonly ObjectPool<ZombieController> _pool;
    private readonly Action<ZombieController> _returnCallback;
    private readonly Action<int> _onZombieKilled;

    public ZombiePool(ZombieController prefab, int initialSize, int maxSize, Action<int> onZombieKilled)
    {
        _prefab = prefab;
        _returnCallback = Release;
        _onZombieKilled = onZombieKilled;

        _container = new GameObject($"Pool_{prefab.name}").transform;

        int safeMaxSize = Mathf.Max(1, maxSize);
        int safeInitilSize = Mathf.Clamp(initialSize, 0, safeMaxSize);

        _pool = new ObjectPool<ZombieController>(createFunc: CreateZombie, actionOnGet: OnTakeFromPool, actionOnRelease: OnReturnToPool, actionOnDestroy: OnDestroyZombie, collectionCheck: true, defaultCapacity: safeInitilSize, maxSize: safeMaxSize);

        Prewarm(safeInitilSize);
    }

    public ZombieController Get()
    {
        return _pool.Get();
    }

    public void Release(ZombieController zombie)
    {
        _pool.Release(zombie);
    }

    public void Dispose()
    {
        _pool?.Dispose();

        if (_container != null)
        {
            UnityEngine.Object.Destroy(_container.gameObject);
        }
    }

    private ZombieController CreateZombie()
    {
        ZombieController instance = UnityEngine.Object.Instantiate(_prefab, _container);
        instance.Initialize(_returnCallback, _onZombieKilled);
        instance.Deactivate();
        instance.gameObject.SetActive(false);
        return instance;
    }

    private void OnTakeFromPool(ZombieController zombie)
    {
        zombie.gameObject.SetActive(true);
    }

    private void OnReturnToPool(ZombieController zombie)
    {
        zombie.Deactivate();
        zombie.gameObject.SetActive(false);
    }

    private void OnDestroyZombie(ZombieController zombie)
    {
        if (zombie != null)
        {
            UnityEngine.Object.Destroy(zombie.gameObject);
        }
    }

    private void Prewarm(int count)
    {
        if (count <= 0)
        {
            return;
        }

        List<ZombieController> buffer = new List<ZombieController>(count);

        for(int i = 0; i < count; i++)
        {
            buffer.Add(_pool.Get());
        }

        for(int i = 0; i < buffer.Count; i++)
        {
            _pool.Release(buffer[i]);
        }
    }
}

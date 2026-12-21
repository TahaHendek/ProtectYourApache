using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ProjectilePool : IDisposable
{
    private readonly Projectile _prefab;
    private readonly Transform _container;
    private readonly ObjectPool<Projectile> _pool;
    private readonly Action<Projectile> _returnCallback;

    public ProjectilePool(Projectile prefab, int initialSize, int maxSize)
    {
        _prefab = prefab;
        _returnCallback = Release;

        _container = new GameObject($"Pool_{prefab.name}").transform;

        int safeMaxSize = Mathf.Max(1, maxSize);
        int safeInitialSize = Mathf.Clamp(initialSize, 0, safeMaxSize);

        _pool = new ObjectPool<Projectile>(createFunc: CreateProjectile, actionOnGet: OnTakeFromPool, actionOnRelease: OnReturnPool, actionOnDestroy: OnDestroyProjectile, collectionCheck: true, defaultCapacity: safeInitialSize, maxSize: safeMaxSize);

        Prewarm(safeInitialSize);
    }

    public Projectile Get()
    {
        return _pool.Get();
    }

    public void Release(Projectile projectile)
    {
        _pool.Release(projectile);
    }

    public void Dispose()
    {
        _pool.Dispose();

        if (_container != null)
        {
            UnityEngine.Object.Destroy(_container.gameObject);
        }
    }

    private Projectile CreateProjectile()
    {
        Projectile instance = UnityEngine.Object.Instantiate(_prefab, _container);

        instance.Initialize(_returnCallback);
        instance.gameObject.SetActive(false);
        return instance;
    }

    private void OnTakeFromPool(Projectile projectile)
    {
        projectile.gameObject.SetActive(true);
    }

    private void OnReturnPool(Projectile projectile)
    {
        projectile.gameObject.SetActive(false);
    }

    private void OnDestroyProjectile(Projectile projectile)
    {
        if (projectile != null)
        {
            UnityEngine.Object.Destroy(projectile.gameObject);
        }
    }

    private void Prewarm(int count)
    {
        if (count <= 0)
        {
            return;
        }

        List<Projectile> buffer = new List<Projectile>(count);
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

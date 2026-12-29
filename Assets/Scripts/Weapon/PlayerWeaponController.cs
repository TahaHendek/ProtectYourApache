using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerInputReader))]
public class PlayerWeaponController : MonoBehaviour
{
    [Header("Aktif Silah Kurulumu")]
    [SerializeField] private WeaponDataSO activeWeapon;
    [SerializeField] private Transform muzzlePoint;

    private readonly Dictionary<Projectile, ProjectilePool> _pools = new Dictionary<Projectile, ProjectilePool>();

    private PlayerInputReader _inputReader;
    private float _fireTimer;
    private bool _isFiringBlocked;
    private bool _waitForFireRelease;

    private void Awake() {
        _inputReader = GetComponent<PlayerInputReader>();
    }

    private void Start() {
        if (activeWeapon != null && activeWeapon.ProjectilePrefab != null)
        {
            GetOrCreatePool(activeWeapon);
        }
    }

    private void Update() {
        if (activeWeapon == null || muzzlePoint == null)
        {
            return;
        }

        if (activeWeapon.ProjectilePrefab == null)
        {
            return;
        }

        if (_fireTimer > 0f)
        {
            _fireTimer -= Time.deltaTime;
        }

        if (_isFiringBlocked)
        {
            return;
        }

        if (_waitForFireRelease)
        {
            if (!_inputReader.IsFirePressed)
            {
                _waitForFireRelease = false;
            }

            return;
        }

        if (!ShouldFireThisFrame())
        {
            if (_fireTimer < 0f)
            {
                _fireTimer = 0f;
            }
            return;
        }

        if (_fireTimer <= 0f)
        {
            float fireInterval = 1f / activeWeapon.FireRate;
            Fire();

            _fireTimer = Mathf.Max(0.001f, fireInterval + _fireTimer);
        }
    }

    private void OnDestroy() {
        foreach(ProjectilePool pool in _pools.Values)
        {
            pool.Dispose();
        }

        _pools.Clear();
    }

    public void EquipWeapon(WeaponDataSO newWeapon, Transform newMuzzlePoint)
    {
        activeWeapon = newWeapon;
        muzzlePoint = newMuzzlePoint;
        _fireTimer = 0f;

        if (activeWeapon != null && activeWeapon.ProjectilePrefab != null)
        {
            GetOrCreatePool(activeWeapon);
        }
    }

    public void SetFiringBlocked(bool blocked)
    {
        _isFiringBlocked = blocked;

        if (!blocked)
        {
            if (_inputReader != null && _inputReader.IsFirePressed)
            {
                _waitForFireRelease = true;
            }
            else
            {
                _waitForFireRelease = false;
            }
        }
    }

    private bool ShouldFireThisFrame()
    {
        if (activeWeapon.FireMod == FireMod.Auto)
        {
            return _inputReader.IsFirePressed;
        }

        return _inputReader.WasFirePressedThisFrame;
    }

    private void Fire()
    {
        ProjectilePool pool = GetOrCreatePool(activeWeapon);
        Vector3 baseDirection = GetBaseFireDirection();
        float halfSpread = activeWeapon.SpreadAngle * 0.5f;

        for(int i = 0; i < activeWeapon.ProjectilesPerShot; i++)
        {
            Vector3 shotDirection = baseDirection;

            if(activeWeapon.SpreadAngle > 0f)
            {
                float randomYaw = Random.Range(-halfSpread, halfSpread);
                shotDirection = Quaternion.Euler(0f, randomYaw, 0f) * baseDirection;
            }

            Projectile projectile = pool.Get();
            projectile.Launch(muzzlePoint.position, shotDirection, activeWeapon.ProjectileSpeed, activeWeapon.ProjectileLifeTime, activeWeapon.Damage, activeWeapon.ProjectileRadius, activeWeapon.HitLayers);
        }
    }

    private Vector3 GetBaseFireDirection()
    {
        Vector3 direction = transform.forward;
        direction.y = 0f;
        return direction.sqrMagnitude > 0.001f ? direction.normalized : Vector3.forward;
    }

    private ProjectilePool GetOrCreatePool(WeaponDataSO weapon)
    {
        Projectile prefab = weapon.ProjectilePrefab;

        if (_pools.TryGetValue(prefab, out ProjectilePool existingPool))
        {
            return existingPool;
        }

        ProjectilePool newPool = new ProjectilePool(prefab, weapon.InitialPoolSize, weapon.MaxPoolSize);

        _pools.Add(prefab, newPool);
        return newPool;
    }
}

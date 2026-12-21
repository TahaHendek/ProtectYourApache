using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Action<Projectile> _onReturnToPool;

    private Vector3 _direction;
    private float _speed;
    private float _lifeTime;
    private float _damage;
    private float _radius;
    private LayerMask _hitLayers;

    private float _elapsedTime;
    private bool _isActive;

    public void Initialize(Action<Projectile> onReturnToPool)
    {
        _onReturnToPool = onReturnToPool;
    }

    public void Launch(Vector3 position, Vector3 direction, float speed, float lifetime, float damage, float radius, LayerMask hitLayers)
    {
        _direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.forward;
        _speed = speed;
        _lifeTime = lifetime;
        _damage = damage;
        _radius = radius;
        _hitLayers = hitLayers;

        _elapsedTime = 0f;
        _isActive = true;

        transform.SetPositionAndRotation(position, Quaternion.LookRotation(_direction));
    }

    private void Update() {
        if (!_isActive)
        {
            return;
        }

        _elapsedTime += Time.deltaTime;

        if (_elapsedTime >= _lifeTime)
        {
            ReturnToPool();
            return;
        }

        float stepDistance = _speed * Time.deltaTime;

        if (stepDistance <= 0f)
        {
            return;
        }

        if (TryHitAlongStep(stepDistance, out RaycastHit hitInfo))
        {
            transform.position = hitInfo.point;

            IDamageable damageable = hitInfo.collider.GetComponentInParent<IDamageable>();
            damageable?.TakeDamage(_damage, hitInfo.point, hitInfo.normal);

            ReturnToPool();
            return;
        }

        transform.position += _direction * stepDistance;
    }

    private bool TryHitAlongStep(float distance, out RaycastHit hitInfo)
    {
        if (_radius >= 0f)
        {
            return Physics.SphereCast(transform.position, _radius, _direction, out hitInfo, distance, _hitLayers, QueryTriggerInteraction.Ignore);
        }

        return Physics.Raycast(transform.position, _direction, out hitInfo, distance, _hitLayers, QueryTriggerInteraction.Ignore);
    }

    private void ReturnToPool()
    {
        if (!_isActive)
        {
            return;
        }

        _isActive = false;
        _onReturnToPool?.Invoke(this);
    }
}

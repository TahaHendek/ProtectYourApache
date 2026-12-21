using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class WeaponLaserSight : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform muzzlePoint;

    [Header("Laser Settings")]
    [Min(0.5f)]
    [SerializeField] private float maxDistance = 30f;

    [Tooltip("Lazerin kesileceği katmanlar")]
    [SerializeField] private LayerMask obstacleLayers;

    [SerializeField] private bool useOwnerHorizontalForward;

    private LineRenderer _lineRenderer;

    private void Awake() {
        _lineRenderer = GetComponent<LineRenderer>();

        _lineRenderer.positionCount = 2;
        _lineRenderer.useWorldSpace = true;
    }

    private void LateUpdate() {
        if (muzzlePoint == null)
        {
            _lineRenderer.enabled = false;
            return;
        }

        _lineRenderer.enabled = true;

        Vector3 startPoint = muzzlePoint.position;
        Vector3 direction = GetLaserDirection();
        Vector3 endPoint = startPoint + (direction * maxDistance);

        if (Physics.Raycast(startPoint, direction, out RaycastHit hitInfo, maxDistance, obstacleLayers, QueryTriggerInteraction.Ignore))
        {
            endPoint = hitInfo.point;
        }

        _lineRenderer.SetPosition(0, startPoint);
        _lineRenderer.SetPosition(1, endPoint);
    }

    private Vector3 GetLaserDirection()
    {
        Vector3 direction = useOwnerHorizontalForward ? transform.forward : muzzlePoint.forward;
        direction.y = 0f;
        return direction.sqrMagnitude > 0.001f ? direction.normalized : Vector3.forward;
    }
}

using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public class HealthBarUI : MonoBehaviour
{
    [Header("Image References")]
    [Tooltip("Image Type = Filled, Fill Method = Horizontal olmalı")]
    [SerializeField] private Image fillImage;

    [Header("Visibilty Settings")]
    [Tooltip("Zombilerde açık (hasar alana kadar gizli), Apache de kapalı (hep görünür) bırak")]
    [SerializeField] private bool hideWhenFull = true;
    [SerializeField] private bool hideWhenZero = true;

    [Header("Color Adjustment")]
    [SerializeField] private bool useHealthColor = true;
    [SerializeField] private Color fullHealthColor = new Color(0.2f, 0.85f, 0.25f);
    [SerializeField] private Color lowHealthColor = new Color(0.9f, 0.2f, 0.2f);

    private Canvas _canvas;
    private IHealth _health;
    private Transform _cameraTransform;
    private bool _isVisible;

    private void Awake() {
        _canvas = GetComponent<Canvas>();
        _health = GetComponentInParent<IHealth>();

        if (_health == null)
        {
            Debug.LogError($"{nameof(HealthBarUI)}: Üst objelerde IHealth bileşeni bulunamadı", this);
            enabled = false;
            return;
        }

        CacheMainCamera();
    }

    private void OnEnable() {
        if (_health == null)
        {
            return;
        }

        _health.OnHealthChanged += HandleHealthChanged;
        UpdateBar(_health.CurrentHealth, _health.MaxHealth);
    }

    private void OnDisable() {
        if (_health == null)
        {
            return;
        }

        _health.OnHealthChanged -= HandleHealthChanged;
    }

    private void LateUpdate() {
        if (!_isVisible)
        {
            return;
        }

        if (_cameraTransform == null)
        {
            CacheMainCamera();

            if (_cameraTransform == null)
            {
                return;
            }
        }

        transform.rotation = _cameraTransform.rotation;
    }

    private void HandleHealthChanged(float current, float max)
    {
        UpdateBar(current, max);
    }

    private void UpdateBar(float current, float max)
    {
        if (max <= 0f)
        {
            SetVisibility(false);
            return;
        }

        float ratio = Mathf.Clamp01(current / max);

        if (fillImage != null)
        {
            fillImage.fillAmount = ratio;

            if (useHealthColor)
            {
                fillImage.color = Color.Lerp(lowHealthColor, fullHealthColor, ratio);
            }
        }

        bool shouldShow = !(hideWhenFull && ratio >= 0.999f) && !(hideWhenZero && ratio <= 0.001f);
        SetVisibility(shouldShow);
    }

    private void SetVisibility(bool visible)
    {
        _isVisible = visible;
        _canvas.enabled = visible;
    }

    private void CacheMainCamera()
    {
        Camera mainCamera = Camera.main;

        if (mainCamera != null)
        {
            _cameraTransform = mainCamera.transform;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

public class BarricadePlacementController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputReader inputReader;
    [SerializeField] private PlayerWeaponController weaponController;
    [SerializeField] private CurrencyManager currencyManager;

    [Header("Shop & Barricade Pairings")]
    [SerializeField] private ShopItemSlotUI[] shopSlots;
    [SerializeField] private BarricadeDataSO[] barricadeDatas;

    [Header("Placement Layers")]
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private LayerMask blockedLayers;

    [Min(1f)]
    [SerializeField] private float maxRayDistance = 150f;

    [Header("Preview Materials")]
    [SerializeField] private Material validPlacementMaterial;
    [SerializeField] private Material invalidPlacementMaterial;

    public bool IsPlacing => _isPlacing;
    
    private static readonly Collider[] _overlapBuffer = new Collider[16];
    private readonly Dictionary<ShopItemDataSO, BarricadeDataSO> _barricadeLookup = new Dictionary<ShopItemDataSO, BarricadeDataSO>();

    private Camera _mainCamera;
    private BarricadeDataSO _activeData;
    private GameObject _previewObject;
    private Renderer[] _previewRenderers;
    private Material[][] _validMaterialArrays;
    private Material[][] _invalidMaterialArrays;

    private bool _isPlacing;
    private bool _canPlaceCurrent;
    private int _lastVisualState = -1;
    private int _placementStartFrame;
    private float _currentYaw;
    private Vector3 _currentPosition;
    private Quaternion _currentRotation = Quaternion.identity;

    private void Awake() {
        _mainCamera = Camera.main;

        if (barricadeDatas == null)
        {
            return;
        }

        for(int i = 0; i < barricadeDatas.Length; i++)
        {
            BarricadeDataSO data = barricadeDatas[i];

            if (data == null || data.ShopItem == null)
            {
                continue;
            }

            if (!_barricadeLookup.ContainsKey(data.ShopItem))
            {
                _barricadeLookup.Add(data.ShopItem, data);
            }
        }
    }

    private void OnEnable() {
        if (shopSlots == null)
        {
            return;
        }

        for(int i = 0; i < shopSlots.Length; i++)
        {
            if (shopSlots[i] != null)
            {
                shopSlots[i].OnPurchaseRequested += HandlePurchaseRequested;
            }
        }
    }

    private void OnDisable() {
        if (shopSlots != null)
        {
            for(int i = 0; i < shopSlots.Length; i++)
            {
                if (shopSlots[i] != null)
                {
                    shopSlots[i].OnPurchaseRequested -= HandlePurchaseRequested;
                }
            }
        }

        CancelPlacement();
    }

    private void Update() {
        if (!_isPlacing || _activeData == null || _previewObject == null)
        {
            return;
        }

        if (inputReader == null || currencyManager == null || _activeData.ShopItem == null || !currencyManager.CanAfford(_activeData.ShopItem.Price) || inputReader.WasCancelPressedThisFrame)
        {
            CancelPlacement();
            return;
        }

        HandleRotationInput();

        if (!TryGetGroundPoint(out Vector3 groundPoint))
        {
            if (_previewObject.activeSelf)
            {
                _previewObject.SetActive(false);
            }

            _canPlaceCurrent = false;
            return;
        }

        if (!_previewObject.activeSelf)
        {
            _previewObject.SetActive(true);
        }

        _currentPosition = groundPoint + Vector3.up * _activeData.PlacementYOffset;
        _currentRotation = Quaternion.Euler(0f, _currentYaw, 0f);
        _previewObject.transform.SetPositionAndRotation(_currentPosition, _currentRotation);

        _canPlaceCurrent = CheckPlacementValid(_currentPosition, _currentRotation);
        UpdatePreviewVisuals(_canPlaceCurrent);

        if (Time.frameCount > _placementStartFrame && inputReader.WasFirePressedThisFrame && _canPlaceCurrent)
        {
            ConfirmPlacement();
        }
    }

    public void StartPlacement(BarricadeDataSO data)
    {
        if (data == null || data.Prefab == null || data.ShopItem == null)
        {
            return;
        }

        if (inputReader == null || currencyManager == null)
        {
            return;
        }

        if (!currencyManager.CanAfford(data.ShopItem.Price))
        {
            return;
        }

        if (_isPlacing && _activeData == data)
        {
            return;
        }

        CancelPlacement();

        _activeData = data;
        _currentYaw = 0f;
        _lastVisualState = -1;
        _canPlaceCurrent = false;
        _placementStartFrame = Time.frameCount;
        _isPlacing = true;

        CreatePreviewInstance(data.Prefab.gameObject);

        if(weaponController != null)
        {
            weaponController.SetFiringBlocked(true);
        }
    }

    public void CancelPlacement()
    {
        if (_previewObject != null)
        {
            Destroy(_previewObject);
            _previewObject = null;
        }

        _previewRenderers = null;
        _validMaterialArrays = null;
        _invalidMaterialArrays = null;
        _activeData = null;
        _isPlacing = false;
        _canPlaceCurrent = false;
        _lastVisualState = -1;

        if (weaponController != null)
        {
            weaponController.SetFiringBlocked(false);
        }
    }

    private void HandlePurchaseRequested(ShopItemDataSO itemData)
    {
        if (itemData == null)
        {
            return;
        }

        if (_barricadeLookup.TryGetValue(itemData, out BarricadeDataSO data))
        {
            StartPlacement(data);
        }
    }

    private void HandleRotationInput()
    {
        float step = _activeData.RotationStep;

        if (inputReader.WasRotateLeftPressedThisFrame)
        {
            _currentYaw -= step;
        }

        if (inputReader.WasRotateRightPressedThisFrame)
        {
            _currentYaw += step;
        }

        _currentYaw = Mathf.Repeat(_currentYaw, 360f);
    }

    private bool TryGetGroundPoint(out Vector3 point)
    {
        if (_mainCamera == null)
        {
            _mainCamera = Camera.main;

            if (_mainCamera == null)
            {
                point = Vector3.zero;
                return false;
            }
        }

        Ray ray = _mainCamera.ScreenPointToRay(inputReader.AimScreenPosition);

        if (Physics.Raycast(ray, out RaycastHit hitInfo, maxRayDistance, groundLayers, QueryTriggerInteraction.Ignore))
        {
            point = hitInfo.point;
            return true;
        }

        point = Vector3.zero;
        return false;
    }

    private bool CheckPlacementValid(Vector3 position, Quaternion rotation)
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return false;
        }

        Vector3 worldCenter = position + (rotation * _activeData.PlacementCheckCenter);
        Vector3 halfExtents = _activeData.PlacementCheckSize * 0.5f;

        int hitCount = Physics.OverlapBoxNonAlloc(worldCenter, halfExtents, _overlapBuffer, rotation, blockedLayers, QueryTriggerInteraction.Ignore);

        return hitCount == 0;
    }

    private void ConfirmPlacement()
    {
        if (!currencyManager.TrySpendMoney(_activeData.ShopItem.Price))
        {
            CancelPlacement();
            return;
        }

        BarricadeHealth placedBarricade = Instantiate(_activeData.Prefab, _currentPosition, _currentRotation);

        placedBarricade.Initialize(_activeData.MaxHealth);
        CancelPlacement();
    }

    private void CreatePreviewInstance(GameObject prefab)
    {
        _previewObject = Instantiate(prefab);
        _previewObject.name = $"Preview_{prefab.name}";
        _previewObject.SetActive(false);

        int ignoreRaycastLayer = LayerMask.NameToLayer("Ignore Raycast");

        if (ignoreRaycastLayer >= 0)
        {
            SetLayerRecursively(_previewObject.transform, ignoreRaycastLayer);
        }

        foreach (Collider col in _previewObject.GetComponentsInChildren<Collider>(true))
        {
            col.enabled = false;
        }

        foreach(NavMeshObstacle obstacle in _previewObject.GetComponentsInChildren<NavMeshObstacle>(true))
        {
            obstacle.enabled = false;
        }

        foreach (BarricadeHealth health in _previewObject.GetComponentsInChildren<BarricadeHealth>(true))
        {
            health.enabled = false;
        }

        foreach (HealthBarUI healthBar in _previewObject.GetComponentsInChildren<HealthBarUI>(true))
        {
            healthBar.enabled = false;
        }

        foreach (Canvas canvas in _previewObject.GetComponentsInChildren<Canvas>(true))
        {
            canvas.enabled = false;
        }

        _previewRenderers = _previewObject.GetComponentsInChildren<Renderer>(true);

        BuildPreviewMaterialArrays(_previewRenderers);
    }

    private void BuildPreviewMaterialArrays(Renderer[] renderers)
    {
        int count = renderers.Length;
        _validMaterialArrays = new Material[count][];
        _invalidMaterialArrays = new Material[count][];

        for(int i = 0; i < count; i++)
        {
            int slotCount = Mathf.Max(1, renderers[i].sharedMaterials.Length);
            Material[] validArray = new Material[slotCount];
            Material[] invalidArray = new Material[slotCount];

            for(int j = 0; j < slotCount; j++)
            {
                validArray[j] = validPlacementMaterial;
                invalidArray[j] = invalidPlacementMaterial;
            }

            _validMaterialArrays[i] = validArray;
            _invalidMaterialArrays[i] = invalidArray;
        }
    }

    private void UpdatePreviewVisuals(bool isValid)
    {
        int newState = isValid ? 1 : 0;

        if (newState == _lastVisualState)
        {
            return;
        }

        Material targetMaterial = isValid ? validPlacementMaterial : invalidPlacementMaterial;
        Material[][] targetArrays = isValid ? _validMaterialArrays : _invalidMaterialArrays;

        if (targetMaterial == null || _previewRenderers == null || targetArrays == null)
        {
            return;
        }

        for(int i = 0; i < _previewRenderers.Length; i++)
        {
            if (_previewRenderers[i] != null)
            {
                _previewRenderers[i].sharedMaterials = targetArrays[i];
            }
        }

        _lastVisualState = newState;
    }

    private static void SetLayerRecursively(Transform root, int layer)
    {
        root.gameObject.layer = layer;

        for(int i = 0; i < root.childCount; i++)
        {
            SetLayerRecursively(root.GetChild(i), layer);
        }
    }

    private void OnDrawGizmos()
    {
        if (!_isPlacing || _activeData == null || _previewObject == null || !_previewObject.activeSelf)
        {
            return;
        }

        Matrix4x4 previousMatrix = Gizmos.matrix;
        Color previousColor = Gizmos.color;

        Gizmos.color = _canPlaceCurrent ? Color.green : Color.red;
        Gizmos.matrix = Matrix4x4.TRS(_currentPosition, _currentRotation, Vector3.one);
        Gizmos.DrawWireCube(_activeData.PlacementCheckCenter, _activeData.PlacementCheckSize);

        Gizmos.matrix = previousMatrix;
        Gizmos.color = previousColor;
    }
}

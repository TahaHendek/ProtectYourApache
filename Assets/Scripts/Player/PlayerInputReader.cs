using UnityEngine;

public class PlayerInputReader : MonoBehaviour
{
    public Vector2 MoveInput {get; private set;}
    public Vector2 AimScreenPosition {get; private set;}
    public bool IsFirePressed {get; private set;}
    public bool WasFirePressedThisFrame {get; private set;}
    public bool WasRotateLeftPressedThisFrame {get; private set;}
    public bool WasRotateRightPressedThisFrame {get; private set;}
    public bool WasCancelPressedThisFrame {get; private set;}

    private PlayerControls _playerControls;

    private void Awake() {
        _playerControls = new PlayerControls();
    }

    private void OnEnable() {
        _playerControls.Player.Enable();
    }

    private void OnDisable() {
        _playerControls.Player.Disable();
    }

    private void Update() {
        MoveInput = _playerControls.Player.Move.ReadValue<Vector2>();
        AimScreenPosition = _playerControls.Player.Aim.ReadValue<Vector2>();
        IsFirePressed = _playerControls.Player.Fire.IsPressed();
        WasFirePressedThisFrame = _playerControls.Player.Fire.WasPressedThisFrame();
        WasRotateLeftPressedThisFrame = _playerControls.Player.RotateLeft.WasPressedThisFrame();
        WasRotateRightPressedThisFrame = _playerControls.Player.RotateRight.WasPressedThisFrame();
        WasCancelPressedThisFrame = _playerControls.Player.CancelPlacement.WasPressedThisFrame();
    }
}

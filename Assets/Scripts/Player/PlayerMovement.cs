using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Move Settings")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float gravity = -20f;

    [Header("Aim Settings")]
    [SerializeField] private float rotationSpeed = 15f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Camera targetCamera;

    private CharacterController _characterController;
    private PlayerInputReader _playerInputReader;

    private float verticalVelocity;

    private void Awake() {
        _characterController = GetComponent<CharacterController>();
        _playerInputReader = GetComponent<PlayerInputReader>();

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    private void Update() {
        MovementHandler();
        AimHandler();
    }

    private void MovementHandler()
    {
        Vector2 input = _playerInputReader.MoveInput;

        Vector3 moveDirection = (transform.right * input.x) + (transform.forward * input.y);

        if (moveDirection.sqrMagnitude > 1f)
        {
            moveDirection.Normalize();
        }

        if (_characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        Vector3 velocity = moveDirection * moveSpeed;
        velocity.y = verticalVelocity;

        _characterController.Move(velocity * Time.deltaTime);
    }

    private void AimHandler()
    {
        if (targetCamera == null)
        {
            return;
        }

        Ray ray = targetCamera.ScreenPointToRay(_playerInputReader.AimScreenPosition);

        Plane aimPlane = new Plane(Vector3.up, new Vector3(0f, transform.position.y, 0f));

        if (aimPlane.Raycast(ray, out float rayDistance))
        {
            Vector3 lookTarget = ray.GetPoint(rayDistance);

            Vector3 directionToLook = lookTarget - transform.position;

            if (directionToLook.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(directionToLook);

                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }
    }

}

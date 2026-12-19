using Unity.Mathematics;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerAnimator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    [Header("Blend Tree Settings")]
    [Tooltip("CharacterController'ın hangi yatay hızda tam değere ulaşacağını belirler(PlayerMovement Move Speed ile eşitle)")]
    [Min(0.01f)]
    [SerializeField] private float maxReferenceSpeed = 3f;

    [Tooltip("MovementBlendTree içindeki run eşik değerine denk gelen üst sınır")]
    [Min(0.01f)]
    [SerializeField] private float maxAnimatorMoveValue = 1f;

    [Tooltip("Bu hızın altındaki hareketler idle olarak kabul edilir")]
    [Min(0f)]
    [SerializeField] private float movementDeadzone = 0.1f;

    [Tooltip("Geri hareket sayılmak için forward yönüyle olan skaler çarpım eşiği")]
    [Range(-1f, 0f)]
    [SerializeField] private float backwardDotThreshold = -0.1f;

    [Tooltip("Animasyon hız geçişinin yumuşaklık süresi")]
    [Min(0f)]
    [SerializeField] private float speedDampTime = 0.1f;

    [Header("Grounded Tolorance")]
    [Tooltip("Küçük zemin tümseklerinde anlık havada kalma titremesini önler")]
    [Min(0f)]
    [SerializeField] private float ungroundedGraceTime = 0.15f;

    public PlayerState CurrentState {get; private set;}

    private CharacterController _characterController;
    private float _ungroundedTimer;

    private void Awake() {
        _characterController = GetComponent<CharacterController>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (animator == null)
        {
            Debug.LogError($"{nameof(PlayerAnimator)}: Animator componenti bulunamadı", this);
            enabled = false;
        }
    }

    private void Start() {
        CurrentState = PlayerState.Idle;
        ApplyStateToAnimator(CurrentState);
    }

    private void LateUpdate() {
        bool isGrounded = EvaluateGrounded();
        Vector3 horizontalVelocity = GetHorizontalVelocity();

        PlayerState nextState = DetermineNextState(isGrounded, horizontalVelocity, out float targetMoveSpeed);

        ChangeState(nextState);
        UpdateMoveSpeedParameter(targetMoveSpeed); 
    }

    private bool EvaluateGrounded()
    {
        if (_characterController.isGrounded)
        {
            _ungroundedTimer = 0f;
            return true;
        }

        _ungroundedTimer += Time.deltaTime;
        return _ungroundedTimer < ungroundedGraceTime;
    }

    private Vector3 GetHorizontalVelocity()
    {
        Vector3 velocity = _characterController.velocity;
        velocity.y = 0f;
        return velocity;
    }

    private PlayerState DetermineNextState(bool isGrounded, Vector3 horizontalVelocity, out float targetMoveSpeed)
    {
        if (!isGrounded)
        {
            targetMoveSpeed = 0f;
            return PlayerState.Airborne;
        }

        float speed = horizontalVelocity.magnitude;

        if (speed <= movementDeadzone)
        {
            targetMoveSpeed = 0f;
            return PlayerState.Idle;
        }

        float normalizedSpeed = Mathf.Clamp01(speed / maxReferenceSpeed);
        float blendMagnitude = normalizedSpeed * maxAnimatorMoveValue;

        Vector3 moveDirection = horizontalVelocity / speed;
        float forwardAlignment = Vector3.Dot(moveDirection, transform.forward);

        if (forwardAlignment < backwardDotThreshold)
        {
            targetMoveSpeed = -blendMagnitude;
            return PlayerState.MovingBackward;
        }

        targetMoveSpeed = blendMagnitude;
        return PlayerState.MovingForward;
    }

    private void ChangeState(PlayerState newState)
    {
        if (CurrentState == newState)
        {
            return;
        }

        CurrentState = newState;
        ApplyStateToAnimator(CurrentState);
    }

    private void ApplyStateToAnimator(PlayerState state)
    {
        switch (state)
        {
            case PlayerState.Airborne:
                animator.SetBool(Consts.PlayerAnimations.GROUNDED_HASH, false);
                break;
            
            case PlayerState.Idle:
            case PlayerState.MovingForward:
            case PlayerState.MovingBackward:
                animator.SetBool(Consts.PlayerAnimations.GROUNDED_HASH, true);
                break;
        }
    }

    private void UpdateMoveSpeedParameter(float targetMoveSpeed)
    {
        animator.SetFloat(Consts.PlayerAnimations.MOVE_SPEED_HASH, targetMoveSpeed, speedDampTime, Time.deltaTime);
    }
}

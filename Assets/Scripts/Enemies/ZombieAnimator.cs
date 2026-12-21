using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(ZombieController))]
[RequireComponent(typeof(NavMeshAgent))]
public class ZombieAnimator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    [Header("Blend Tree Settings")]
    [Tooltip("Walk Blend Tree içindeki zombie_walk_forward eşik değeri")]
    [Min(0.01f)]
    [SerializeField] private float maxAnimatorMoveValue = 1f;

    [Tooltip("Bu hızın altındaki hareketler zombie_idle kabul edilir")]
    [Min(0f)]
    [SerializeField] private float movementDeadzone = 0.05f;

    [Tooltip("MoveSpeed geçişinin yumuşaklık süresi")]
    [Min(0f)]
    [SerializeField] private float speedDampTime = 0.1f;

    private ZombieController _zombieController;
    private NavMeshAgent _agent;

    private void Awake() {
        _zombieController = GetComponent<ZombieController>();
        _agent = GetComponent<NavMeshAgent>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (animator == null)
        {
            Debug.LogError($"{nameof(ZombieAnimator)}: Animator bileşeni bulunamadı", this);
            enabled = false;
        }
    }
    
    private void OnEnable() {
        _zombieController.OnSpawned += HandleSpawned;
        _zombieController.OnAttacked += HandleAttacked;
        _zombieController.OnDied += HandleDied;
    }

    private void OnDisable() {
        if (_zombieController == null)
        {
            return;
        }

        _zombieController.OnSpawned -= HandleSpawned;
        _zombieController.OnAttacked -= HandleAttacked;
        _zombieController.OnDied -= HandleDied;
    }

    private void LateUpdate() {
        if (_zombieController.CurrentState == ZombieState.Dead)
        {
            return;
        }

        float targetMoveSpeed = 0f;

        if (_zombieController.CurrentState == ZombieState.Chasing && _agent.enabled)
        {
            Vector3 velocity = _agent.velocity;
            velocity.y = 0f;

            float speed = velocity.magnitude;

            if (speed >= movementDeadzone && _agent.speed > 0.01f)
            {
                float normalizedSpeed = Mathf.Clamp01(speed / _agent.speed);
                targetMoveSpeed = normalizedSpeed * maxAnimatorMoveValue;
            }
        }

        animator.SetFloat(Consts.ZombieAnimations.MOVE_SPEED_HASH, targetMoveSpeed, speedDampTime, Time.deltaTime);
    }

    private void HandleSpawned()
    {
        animator.ResetTrigger(Consts.ZombieAnimations.ATTACK_HASH);
        animator.ResetTrigger(Consts.ZombieAnimations.DEAD_HASH);
        animator.ResetTrigger(Consts.ZombieAnimations.RESET_HASH);
        animator.SetFloat(Consts.ZombieAnimations.MOVE_SPEED_HASH, 0f);

        if (animator.keepAnimatorStateOnDisable)
        {
            animator.SetTrigger(Consts.ZombieAnimations.RESET_HASH);
        }
    }


    private void HandleAttacked()
    {
        animator.SetTrigger(Consts.ZombieAnimations.ATTACK_HASH);
    }

    private void HandleDied()
    {
        animator.ResetTrigger(Consts.ZombieAnimations.ATTACK_HASH);
        animator.SetTrigger(Consts.ZombieAnimations.DEAD_HASH);
        animator.SetFloat(Consts.ZombieAnimations.MOVE_SPEED_HASH, 0f);
    }
}

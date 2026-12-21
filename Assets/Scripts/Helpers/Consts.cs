using UnityEngine;

public static class Consts
{
    public static class PlayerAnimations
    {
        public const string MOVE_SPEED = "MoveSpeed";
        public const string GROUNDED = "Grounded";

        public static readonly int MOVE_SPEED_HASH = Animator.StringToHash(MOVE_SPEED);
        public static readonly int GROUNDED_HASH = Animator.StringToHash(GROUNDED);
    }

    public static class ZombieAnimations
    {
        public const string MOVE_SPEED = "MoveSpeed";
        public const string ATTACK = "Attack";
        public const string DEAD = "Dead";
        public const string RESET = "Reset";

        public static readonly int MOVE_SPEED_HASH = Animator.StringToHash(MOVE_SPEED);
        public static readonly int ATTACK_HASH = Animator.StringToHash(ATTACK);
        public static readonly int DEAD_HASH = Animator.StringToHash(DEAD);
        public static readonly int RESET_HASH = Animator.StringToHash(RESET);
    }
}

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
}

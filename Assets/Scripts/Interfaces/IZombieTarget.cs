using UnityEngine;

public interface IZombieTarget
{
    Vector3 Position {get;}
    bool IsDestroyed {get;}

    Vector3 GetClosestPoint(Vector3 fromPosition);
    void ApplyDamage(float amount);
}

using UnityEngine;

public class PlayerMovement : CharacterMovement
{
    public void OnMove(Vector2 movement)
    {
        SetDirection(new Vector3(movement.x, 0, movement.y).normalized);
    }

    public void OnIdle()
    {
        SetDirection(Vector3.zero);
    }
}

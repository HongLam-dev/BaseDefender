using System;
using System.Collections;
using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    protected float moveSpeed = 5f;
    protected float speedMultiplier=1;
    public event Action<Vector3,float> OnMovement;
    protected Vector3 externalVelocity;
    protected Vector3 moveDirection=Vector3.zero;
    protected Rigidbody rb;
    private Vector3 movementVelocity;
    private Coroutine dashCoroutine;

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public virtual void SetMoveSpeed(float speed)
    {
        moveSpeed = speed;
    }

    public void SetDirection(Vector3 direction)
    {
        moveDirection = direction.normalized;
        OnMovement?.Invoke(direction,speedMultiplier);
    }

    public virtual void Stop()
    {
        speedMultiplier = 0;
    }

    public void AddExternalForce(Vector3 direction, float force)
    {
        externalVelocity += direction.normalized * force;
    }

   protected virtual void FixedUpdate()
    {
        movementVelocity = moveDirection * moveSpeed;

        Vector3 movement = movementVelocity * speedMultiplier + externalVelocity;
        rb.linearVelocity = new Vector3(movement.x, rb.linearVelocity.y, movement.z);

        externalVelocity = Vector3.zero;
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = multiplier;
    }

    public void Dash(Vector3 direction, float distance, float duration)
    {
        if (duration == 0)
            return;

        if (dashCoroutine != null)
            StopCoroutine(dashCoroutine);

        moveDirection = direction.normalized;

        float speed = distance / duration;
        float speedMultiplier = speed / moveSpeed;

        dashCoroutine = StartCoroutine(
            DashCoroutine(speedMultiplier, duration)
        );
    }

    private IEnumerator DashCoroutine(float speedMultiplier, float duration)
    {
        SetSpeedMultiplier(speedMultiplier);

        yield return new WaitForSeconds(duration);

        moveDirection = Vector3.zero;
        SetSpeedMultiplier(1);

        dashCoroutine = null;
    }
}

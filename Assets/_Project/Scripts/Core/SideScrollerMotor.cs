using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

internal sealed class SideScrollerMotor
{
    const float WalkSpeed = 4.5f;
    const float RunSpeed = 7.6f;
    const float Acceleration = 36f;
    const float JumpSpeed = 13.05f;

    readonly Rigidbody2D player;
    readonly MonoBehaviour host;
    readonly Collider2D body;
    readonly Animator animator;
    readonly InputAction move, jump, sprint;
    readonly ContactPoint2D[] contacts = new ContactPoint2D[12];
    readonly ContactFilter2D ground = new()
        { useTriggers = false, useNormalAngle = true, minNormalAngle = 45, maxNormalAngle = 135 };
    float jumpUntil = -1, groundedUntil = -1;
    bool right = true, rising;
    string animationName;

    public SideScrollerMotor(MonoBehaviour host, Rigidbody2D player, InputActionMap actions)
    {
        this.host = host;
        this.player = player;
        body = player.GetComponent<Collider2D>();
        animator = player.GetComponentInChildren<Animator>();
        move = actions.FindAction("Move", true);
        jump = actions.FindAction("Jump", true);
        sprint = actions.FindAction("Sprint", true);
    }

    public void ReadInput()
    {
        if (jump.WasPressedThisFrame()) jumpUntil = Time.time + .12f;
    }

    public void Respawn(Vector2 position)
    {
        player.position = position;
        player.linearVelocity = Vector2.zero;
        groundedUntil = jumpUntil = -1;
        rising = false;
    }

    public void Step(float speedMultiplier = 1, float flow = 0)
    {
        var input = move.ReadValue<Vector2>();
        var velocity = player.linearVelocity;
        int count = body.GetContacts(ground, contacts);
        bool supported = count > 0 && velocity.y <= .1f;
        if (supported && input.y < -.5f)
        {
            for (int i = 0; i < count; i++)
            {
                var platform = contacts[i].collider;
                if (!platform.usedByEffector) continue;
                host.StartCoroutine(Drop(platform));
                groundedUntil = jumpUntil = -1;
                supported = false;
                velocity.y = -2;
            }
        }

        if (supported) groundedUntil = Time.time + .1f;
        float speed = (sprint.IsPressed() ? RunSpeed : WalkSpeed) * speedMultiplier;
        velocity.x = Mathf.MoveTowards(velocity.x, input.x * speed + flow, Acceleration * Time.fixedDeltaTime);
        if (jumpUntil >= Time.time && groundedUntil >= Time.time)
        {
            jumpUntil = groundedUntil = -1;
            velocity.y = JumpSpeed;
            rising = true;
        }
        if (rising && !jump.IsPressed()) velocity.y = Mathf.Min(velocity.y, 6.5f);
        if (velocity.y <= 0) rising = false;
        player.gravityScale = velocity.y < 0 ? 4.5f : 2.5f;
        player.linearVelocity = velocity;
        Animate(velocity);
    }

    IEnumerator Drop(Collider2D platform)
    {
        Physics2D.IgnoreCollision(body, platform);
        yield return new WaitForSeconds(.3f);
        if (body && platform) Physics2D.IgnoreCollision(body, platform, false);
    }

    void Animate(Vector2 velocity)
    {
        if (!animator) return;
        if (Mathf.Abs(velocity.x) > .05f) right = velocity.x > 0;
        string state = (Mathf.Abs(velocity.y) > .2f ? "jump_" :
            Mathf.Abs(velocity.x) > .05f ? "walk_" : "idle_") + (right ? "right" : "left");
        if (animationName == state) return;
        if (animator.HasState(0, Animator.StringToHash(state))) animator.Play(state);
        animationName = state;
    }
}

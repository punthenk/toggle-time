using Godot;

public partial class PlayerMovement : CharacterBody2D
{
    [ExportGroup("Movement")]
    [Export] public float MaxSpeed = 800.0f;
    [Export] public float Acceleration = 6000.0f;
    [Export] public float Deceleration = 8000.0f;

    [ExportGroup("Jump")]
    [Export] public float JumpForce = 700.0f;
    [Export] public float Gravity = 2000.0f;
    [Export] public float FallGravityMultiplier = 1.5f;

    [ExportGroup("Forgiveness")]
    [Export] public float CoyoteTime = 0.08f;
    [Export] public float JumpBufferTime = 0.1f;

    private float _coyoteTimer;
    private float _bufferTimer;

    public override void _Ready()
    {
        PlatformOnLeave = PlatformOnLeaveEnum.AddUpwardVelocity;
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;

        HandleHorizontalMovement(dt);
        HandleJump(dt);
        HandleGravity(dt);

        MoveAndSlide();
    }

    private void HandleHorizontalMovement(float delta)
    {
        float direction = Input.GetAxis("move_left", "move_right");

        float targetSpeed = direction * MaxSpeed;
        // if (direction != 0.0f)
        //     targetSpeed = Mathf.MoveToward(Velocity.X, direction * MaxSpeed, Acceleration * delta);
        // else
        //     targetSpeed = Mathf.MoveToward(Velocity.X, 0.0f, Deceleration * delta);

        float acceleration = Mathf.IsZeroApprox(direction) ? Deceleration : Acceleration;
        // Velocity = new Vector2(Mathf.MoveToward(Velocity.X, targetSpeed, acceleration * delta), Velocity.Y);
        float newVelocityY = Mathf.MoveToward(Velocity.X, targetSpeed, acceleration * delta);
        Velocity = new Vector2(newVelocityY, Velocity.Y);
    }

    private void HandleJump(float delta)
    {
        _coyoteTimer = IsOnFloor() ? CoyoteTime : _coyoteTimer - delta;
        _bufferTimer = Input.IsActionJustPressed("jump") ? JumpBufferTime : _bufferTimer - delta;

        if (_bufferTimer > 0f && _coyoteTimer > 0f)
        {
            Velocity = new Vector2(Velocity.X, Velocity.Y - JumpForce);
            _bufferTimer = 0f;
            _coyoteTimer = 0f;
        }
    }

    private void HandleGravity(float delta)
    {
        if (!IsOnFloor())
        {
            float gravityMultiplier = Velocity.Y > 0 ? FallGravityMultiplier : 1.0f;

            Velocity += Vector2.Down * Gravity * gravityMultiplier * delta;
        }
    }
}
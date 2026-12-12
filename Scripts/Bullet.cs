using Godot;

public partial class Bullet : RigidBody2D
{
    [Export] private float _speed = 600f;
    [Export] private float _lifetimeMs = 1000f;

    public Vector2 Direction = Vector2.Left;

    public override void _Ready()
    {
        GravityScale = 0.6f;
        LockRotation = true;

        LinearVelocity = Direction * _speed;
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        // GlobalPosition += Direction * _speed * dt;

        _lifetimeMs -= dt * 1000;
        if (_lifetimeMs <= 0f)
            QueueFree();
    }
}
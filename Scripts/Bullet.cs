using Godot;

public partial class Bullet : RigidBody2D
{
    [Export] private float _speed = 600f;
    [Export] private float _lifetimeMs = 1000f;
    [Export] private Area2D _area;

    public Vector2 Direction = Vector2.Left;

    public override void _Ready()
    {
        GravityScale = 0.6f;
        LockRotation = true;

        LinearVelocity = Direction * _speed;

        if (_area != null)
            _area.BodyEntered += OnBodyEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        // GlobalPosition += Direction * _speed * dt;

        _lifetimeMs -= dt * 1000;
        if (_lifetimeMs <= 0f)
            QueueFree();
    }

    private void OnBodyEntered(Node body)
    {
        if (!GameManager.IsPaused)
        {
            if (body is PlayerMovement player)
                GameManager.RequestRestart();
        }

        QueueFree();
    }
}
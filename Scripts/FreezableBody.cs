using Godot;

public partial class FreezableBody : Node
{
    private RigidBody2D _rb;
    private Vector2 _savedLinear;
    private float _savedAngular;

    public override void _Ready()
    {
        _rb = GetParent<RigidBody2D>();
        _rb.FreezeMode = RigidBody2D.FreezeModeEnum.Kinematic;
        AddToGroup("freezable");
    }

    public void FreezeNow()
    {
        GD.Print("FreezableBody.FreezeNow()");
        _savedLinear = _rb.LinearVelocity;
        _savedAngular = _rb.AngularVelocity;
        _rb.LinearVelocity = Vector2.Zero;
        _rb.AngularVelocity = 0f;
        _rb.Freeze = true;
    }

    public void Unfreeze()
    {
        _rb.Freeze = false;
        _rb.LinearVelocity = _savedLinear;
        _rb.AngularVelocity = _savedAngular;
    }
}
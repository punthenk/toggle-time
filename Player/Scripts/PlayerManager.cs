using Godot;

public partial class PlayerManager : Node
{
    [Export] private float _lowestYPos = 600f;

    private PlayerMovement _player;

    public override void _Ready()
    {
        _player = GetParent<PlayerMovement>();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_player.GlobalPosition.Y >= _lowestYPos)
            GameManager.RequestRestart();
    }
}
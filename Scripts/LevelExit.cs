using Godot;

public partial class LevelExit : Area2D
{
    [Export] private PackedScene _nextLevel;
    [Export] private CollisionShape2D _shape;
    [Export] private Node2D _player;

    private bool _loading = false;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        BodyEntered += OnBodyEntered;
    }

    public override void _Process(double delta)
    {
        if (_loading)
            return;

        var rect = ((RectangleShape2D)_shape.Shape).GetRect();
        var worldRect = new Rect2(_shape.GlobalPosition + rect.Position, rect.Size);

        if (worldRect.HasPoint(_player.GlobalPosition))
        {
            _loading = true;
            GetTree().Paused = false;
            CallDeferred(nameof(LoadNext));
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is not PlayerMovement)
            return;

        GD.Print("Entered player movement");

        // Deferred, because you cannot switch scenes while in a physics callback
        CallDeferred(nameof(LoadNext));
    }

    private void LoadNext()
    {
        _loading = true;
        if (_nextLevel == null)
            GetTree().CallDeferred("quit");

        GetTree().Paused = false;
        GetTree().ChangeSceneToPacked(_nextLevel);
    }
}
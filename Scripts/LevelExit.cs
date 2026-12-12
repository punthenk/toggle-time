using Godot;

public partial class LevelExit : Area2D
{
    [Export] private PackedScene _nextLevel;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        BodyEntered += OnBodyEntered;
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
        if (_nextLevel == null)
            GetTree().CallDeferred("quit");

        GetTree().ChangeSceneToPacked(_nextLevel);
    }
}
using Godot;

public partial class Spawner : Node2D
{
    [Export] private PackedScene _scene;
    [Export] private Vector2 _spawnPosition;
    [Export] private float _spawnIntervalMs;

    private float _timer = 0;

    public override void _Process(double delta)
    {
        if (_timer >= _spawnIntervalMs)
        {
            var newObject = _scene.Instantiate<Node2D>();
            GetTree().Root.AddChild(newObject);
            newObject.GlobalPosition = _spawnPosition;
            _timer = 0;
        }

        _timer += (float)delta * 1000; // to milliseconds
    }
}
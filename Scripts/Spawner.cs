using Godot;

public partial class Spawner : Node2D
{
    [Export] private PackedScene _scene;
    [Export] private Marker2D _spawnPosition;
    [Export] private float _spawnIntervalMs;
    [Export] private float _waitBeforeFirstSpawnMs = 0;

    private float _timer = 0;
    private bool _hasSpawnedFirst = false;

    public override void _PhysicsProcess(double delta)
    {
        if (!_hasSpawnedFirst && _waitBeforeFirstSpawnMs != 0)
        {
            // wait for the first time to spawn
            if (!_hasSpawnedFirst && _timer < _waitBeforeFirstSpawnMs)
            {
                _timer += (float)delta * 1000;
                return;
            }
            else
            {
                GD.Print("Has spawned first");
                _hasSpawnedFirst = true;
                _timer = 0;
            }
        }

        if (_timer >= _spawnIntervalMs)
        {
            var newObject = _scene.Instantiate<Node2D>();
            GetTree().CurrentScene.AddChild(newObject);
            newObject.GlobalPosition = _spawnPosition.GlobalPosition;
            newObject.ResetPhysicsInterpolation();
            _timer = 0;
        }

        _timer += (float)delta * 1000; // to milliseconds
    }
}
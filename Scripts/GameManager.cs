using Godot;

[GlobalClass]
public partial class GameManager : Node
{
    public static event System.Action RestartRequested;
    public static void RequestRestart() => RestartRequested?.Invoke();
    public override void _EnterTree() => RestartRequested += Restart;
    public override void _ExitTree() => RestartRequested -= Restart;


    [ExportSubgroup("UI")]
    [Export] private UI _ui; // not nice I know

    private const string TIME_TOGGLE_ACTION = "time_toggle";
    private bool _switching;

    public static bool IsPaused { get; private set; } = false;

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed(TIME_TOGGLE_ACTION))
            ToggleTimeStop();
    }

    private async void ToggleTimeStop()
    {
        if (_switching)
            return;

        _switching = true;

        if (!GetTree().Paused)
        {
            IsPaused = true;
            GetTree().CallGroup("freezable", "FreezeNow");

            // laat de physics server het bevroren blok eerst synchroniseren
            await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
            await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);

            _ui.Pause();
            GetTree().Paused = true;
        }
        else
        {
            IsPaused = false;
            _ui.Play();
            GetTree().Paused = false;
            GetTree().CallGroup("freezable", "Unfreeze");
        }

        _switching = false;
    }

    private void Restart()
    {
        // if game mode is paused unpause when restarting level
        if (GetTree().Paused)
            ToggleTimeStop();

        GetTree().CallDeferred("reload_current_scene");
    }
}
using Godot;

public partial class PlayerManager : Node
{
    private const string TIME_TOGGLE_ACTION = "time_toggle";
    private bool _switching;

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed(TIME_TOGGLE_ACTION))
        {
            ToggleTimeStop();
        }
    }

    private async void ToggleTimeStop()
    {
        if (_switching) return;
        _switching = true;

        if (!GetTree().Paused)
        {
            GetTree().CallGroup("freezable", "FreezeNow");

            // laat de physics server het bevroren blok eerst synchroniseren
            await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
            await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);

            GetTree().Paused = true;
        }
        else
        {
            GetTree().Paused = false;
            GetTree().CallGroup("freezable", "Unfreeze");
        }

        _switching = false;
    }
}
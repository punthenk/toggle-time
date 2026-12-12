using Godot;

[GlobalClass]
public partial class GameManager : Node
{
    [Export] private PlayerMovement _player;
    [Export] private float _lowestYPos;

    [Export] private CanvasLayer _pauseOverlay;
    [Export] private PauseIcon _pauseIcon;

    private const string TIME_TOGGLE_ACTION = "time_toggle";
    private bool _switching;

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed(TIME_TOGGLE_ACTION))
            ToggleTimeStop();


        // when player is too low (probably because he fell) restart the level.
        if (_player.GlobalPosition.Y >= _lowestYPos)
        {
            // if game mode is paused unpause when restarting level
            if (GetTree().Paused)
                ToggleTimeStop();

            GetTree().ReloadCurrentScene();
        }
    }

    private async void ToggleTimeStop()
    {
        if (_switching)
            return;

        _switching = true;

        if (!GetTree().Paused)
        {
            GetTree().CallGroup("freezable", "FreezeNow");

            // laat de physics server het bevroren blok eerst synchroniseren
            await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
            await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);

            _pauseIcon.UpdateIcon(isPaused: false);
            _pauseOverlay.Visible = true;
            GetTree().Paused = true;
        }
        else
        {
            _pauseIcon.UpdateIcon(isPaused: true);
            _pauseOverlay.Visible = false;
            GetTree().Paused = false;
            GetTree().CallGroup("freezable", "Unfreeze");
        }

        _switching = false;
    }
}
using Godot;

public partial class PauseIcon : TextureButton
{
    [Export] private Texture2D _playIcon;
    [Export] private Texture2D _pauseIcon;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
    }

    public void UpdateIcon(bool isPaused)
    {
        TextureNormal = isPaused ? _playIcon : _pauseIcon;
    }
}
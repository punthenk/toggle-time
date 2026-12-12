using Godot;
using System;

public partial class UI : Control
{
	[Export] private CanvasLayer _pauseOverlay;
	[Export] private PauseIcon _pauseIconButton;

	public override void _Ready()
	{
		Play(); // because game start is play mode
	}

	public void Pause()
	{
		_pauseIconButton.UpdateIcon(isPaused: false);
		_pauseOverlay.Visible = true;
	}

	public void Play()
	{
		_pauseIconButton.UpdateIcon(isPaused: true);
		_pauseOverlay.Visible = false;
	}
}

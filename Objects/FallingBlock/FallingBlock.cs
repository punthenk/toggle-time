using Godot;
using System;

public partial class FallingBlock : RigidBody2D
{
	[Export] private float _lowestPosition;

	public override void _Process(double delta)
	{
		if (GlobalPosition.Y >= _lowestPosition)
			QueueFree();
	}
}

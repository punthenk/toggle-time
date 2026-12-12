using Godot;
using System;

public partial class EnemyAI : Node
{
	[Export] private PackedScene _bulletScene;
	[Export] private float _travelDistance = 200f;   // how low he goes from starting position
	[Export] private float _tripDurationMs = 2000f;  // milliseconds for going 1 time up and down
	[Export] private float _fireIntervalMs = 1.2f;
	[Export] private Vector2 _shootDirection = Vector2.Left;

	private CharacterBody2D _body;
	private Vector2 _start;
	private Vector2 _end;
	private float _t;
	private float _dir = 1f;
	private float _fireTimerMs;

	public override void _Ready()
	{
		_body = GetParent<CharacterBody2D>();
		if (_body == null)
			throw new NullReferenceException("_body is not set");

		_start = _body.GlobalPosition;
		_end = _start + Vector2.Up * _travelDistance;
		_fireTimerMs = _fireIntervalMs;
	}

	public override void _PhysicsProcess(double delta)
	{
		float dt = (float)delta;

		Move(dt);
		HandleShooting(dt);
	}

	private void Move(float dt)
	{
		_t += _dir * dt / _tripDurationMs * 1000;

		if (_t >= 1f)
		{
			_t = 1f;
			_dir = -1f;
		}
		else if (_t <= 0f)
		{
			_t = 0f;
			_dir = 1f;
		}

		_body.GlobalPosition = _start.Lerp(_end, Mathf.SmoothStep(0f, 1f, _t));
	}

	private void HandleShooting(float dt)
	{
		_fireTimerMs -= dt * 1000;
		if (_fireTimerMs > 0f)
			return;

		_fireTimerMs = _fireIntervalMs;
		Shoot();
	}

	private void Shoot()
	{
		var bullet = _bulletScene.Instantiate<Bullet>();
		GetTree().CurrentScene.AddChild(bullet);
		bullet.GlobalPosition = _body.GlobalPosition;
		bullet.ResetPhysicsInterpolation();
		bullet.Direction = _shootDirection.Normalized();
	}
}

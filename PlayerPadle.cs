using Godot;
using System;
using System.Linq;

public partial class PlayerPadle : Area2D
{
	private Vector2 startPosition;
	public Vector2 ScreenSize { get; set; }
	public Vector2 PadelSize { get; set; }
	private bool IsInProgress = false;
	private const float Speed = 200f;
	private float MinPolygonHeight;
	private float MaxPolygonHeight;
	public override void _Ready()
	{
		startPosition = Position;
		ScreenSize = GetViewportRect().Size;
		var collisionPoly = GetNode<CollisionPolygon2D>("CollisionPolygon2D").GetPolygon();
		MaxPolygonHeight = collisionPoly.Max((v) => v.Y);
		MinPolygonHeight = collisionPoly.Min((v) => v.Y);
	}

	public override void _Process(double delta)
	{
		if (!IsInProgress)
		{
			return;
		}
		var velocity = Vector2.Zero;
		GD.Print(Position.Y + MaxPolygonHeight);
		if (Input.IsActionPressed("ui_down") && Position.Y + MaxPolygonHeight < ScreenSize.Y)
		{
			velocity.Y += 1;
		}

		if (Input.IsActionPressed("ui_up") && Position.Y + MinPolygonHeight > 0)
		{
			velocity.Y -= 1;
		}
		Position += velocity * Speed * (float)delta;
	}

	public void OnGameStateChange()
	{
		IsInProgress = !IsInProgress;
		if (IsInProgress)
		{
			Position = startPosition;
		}
	}
}

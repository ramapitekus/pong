using Godot;
using System;
using System.Runtime.CompilerServices;

public partial class Player1 : Area2D
{
	private bool IsInProgress = false;
	private Vector2 startPosition;
	public Vector2 ScreenSize { get; set; }
	public Vector2 PadelSize { get; set; }
	public override void _Ready()
	{
		startPosition = Position;
		ScreenSize = GetViewportRect().Size;
		PadelSize = (GetNode<CollisionShape2D>("Player1Shape").Shape as RectangleShape2D).GetSize();
	}

	public override void _Process(double delta)
	{
		if (!IsInProgress)
		{
			return;
		}
		var velocity = Vector2.Zero;
		velocity.X = 0;
		if (Input.IsActionPressed("ui_down") && Position.Y + PadelSize.Y/2 < ScreenSize.Y)
		{
			velocity.Y += 1;
		}

		if (Input.IsActionPressed("ui_up") && Position.Y - PadelSize.Y/2 > 0)
		{
			velocity.Y -= 1;
		}
		Position += velocity * 200f * (float)delta;
	}

	public void GameInProgress()
	{
		GD.Print("Game state change");
		IsInProgress = !IsInProgress;
		if (IsInProgress)
		{
			Position = startPosition;
		}
	}
}

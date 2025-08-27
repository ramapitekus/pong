using Godot;
using System;
using System.ComponentModel.Design;
using System.Security.AccessControl;

public partial class Ball : Area2D
{
	[Signal]
	public delegate void GameOverEventHandler();
	private bool GameInProgress;
	private int right = 1;
	public Vector2 ScreenSize { get; set; }
	private Vector2 startPosition;
	public override void _Ready()
	{
		Hide();
		startPosition = Position;
		ScreenSize = GetViewportRect().Size;
		var startButton = GetNode<Button>("../StartButton");
		startButton.Pressed += OnStartButtonPressed;
		AreaEntered += OnAreaEntered;
	}

	public void OnStartButtonPressed()
	{
		Show();
		GameInProgress = true;
	}

	public override void _Process(double delta)
	{
		var velocity = Vector2.Zero;
		velocity.X = -1;
		velocity.Y = 0;
		if (GameInProgress)
		{
			Position += right * velocity * 200f * (float)delta;
			if (ScreenSize.X < Position.X | 0 > Position.X)
			{
				GameInProgress = false;
				EmitSignal(SignalName.GameOver);
				Position = startPosition;
				Hide();
			}
		}
	}
	public void OnAreaEntered(Node2D area)
	{
		right *= -1;
	}
}

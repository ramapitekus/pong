using Godot;
using System;

public partial class Main : Node2D
{
	[Signal]
	public delegate void GameInProgressEventHandler();
	public override void _Ready()
	{
		var startButton = GetNode<Button>("StartButton");
		startButton.Pressed += OnStartButtonPressed;
	}

	public override void _Process(double delta)
	{
	}


	public void OnStartButtonPressed()
	{
		GetNode<Button>("StartButton").Hide();
		EmitSignal(SignalName.GameInProgress);
	}

	public void OnBallGameOver()
	{
		EmitSignal(SignalName.GameInProgress);
		GetNode<Button>("StartButton").Show();
	}
}

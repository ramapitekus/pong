using Godot;

public partial class GameState : Node
{
	[Signal]
	public delegate void OnGameStateChangeEventHandler();
	public static GameState Instance { get; private set; }
	
	public override void _Ready()
	{
		Instance = this;
	}
}

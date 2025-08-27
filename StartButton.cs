using Godot;

public partial class StartButton : Button
{
	public override void _Ready()
	{
		Pressed += OnPressed;
	}

	public void OnPressed()
	{
		GameState.Instance.EmitSignal(GameState.SignalName.OnGameStateChange);
	}

	public void OnGameStateChange()
	{
		Visible = !Visible;
	}
}

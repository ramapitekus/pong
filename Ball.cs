using Godot;

public partial class Ball : Area2D
{
	private bool GameInProgress;
	private const float Speed = 200f;
	public Vector2 ScreenSize { get; set; }
	private Vector2 startPosition;
	private Vector2 velocity;
	public override void _Ready()
	{
		Hide();
		startPosition = Position;
		ScreenSize = GetViewportRect().Size;
		AreaEntered += _ => { velocity.X *= -1; };
		velocity = Vector2.Zero;
		velocity.X = -1;
		velocity.Y = 0.5F;
	}

	public void OnGameStateChange()
	{
		GameInProgress = !GameInProgress;
		Visible = GameInProgress;
		Position = startPosition;
	}

	public override void _Process(double delta)
	{
		// TODO: Nejak randomizovat ten smer
		if (GameInProgress)
		{
			Position +=  velocity * Speed * (float)delta;
			if (ScreenSize.X < Position.X || 0 > Position.X)
			{
				GameState.Instance.EmitSignal(GameState.SignalName.OnGameStateChange);
			}
			if (0 > Position.Y || ScreenSize.Y < Position.Y)
			{

				GD.Print(Position.Y);
				velocity.Y *= -1;
			}
		}
	}
}

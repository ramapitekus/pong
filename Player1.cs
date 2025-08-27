using Godot;

public partial class Player1 : Area2D
{
	private bool IsInProgress = false;
	private const float Speed = 200f;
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
		// Don't let the player move the Padel if game not in progress.
		if (!IsInProgress)
		{
			return;
		}
		var velocity = Vector2.Zero;
		if (Input.IsActionPressed("ui_down") && Position.Y + PadelSize.Y/2 < ScreenSize.Y)
		{
			velocity.Y += 1;
		}

		if (Input.IsActionPressed("ui_up") && Position.Y - PadelSize.Y/2 > 0)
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

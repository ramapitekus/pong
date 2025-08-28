using System.Linq;
using Godot;

public partial class Polygon2d : Polygon2D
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
		MaxPolygonHeight = GetPolygon().Max((v) => v.Y);
		MinPolygonHeight = GetPolygon().Min((v) => v.Y);
		PadelSize = (GetNode<CollisionShape2D>("Player1Shape").Shape as RectangleShape2D).GetSize();
	}

	public override void _Process(double delta)
	{
		if (!IsInProgress)
		{
			return;
		}
		var velocity = Vector2.Zero;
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

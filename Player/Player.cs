using Godot;

// ReSharper disable once CheckNamespace
public partial class Player : Area2D
{
	#region Methods
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Vector2 velocity = Vector2.Zero;
		if (Input.IsActionPressed("MoveRight")) velocity = Vector2.Right * 100;
		if (Input.IsActionPressed("MoveLeft")) velocity = Vector2.Left * 100;

		Position += velocity * (float)delta;
		Position = new Vector2(Mathf.Clamp(Position.X, 0, ScreenSize.X), Position.Y);
	}
	#endregion

	#region Properties
	public Vector2 ScreenSize { get; protected set; } 
	#endregion
}

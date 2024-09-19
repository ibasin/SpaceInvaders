using Godot;

// ReSharper disable once CheckNamespace
public partial class Missile : Area2D
{
    #region Overrides
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        var velocity = Vector2.Up * 700;
        Position += velocity * (float)delta;
    }
    #endregion

    #region Methods
    public void OnScreenExited()
    {
        QueueFree();
    }
    public void Start(Vector2 position)
    {
        Position = position;
        Show();
    }
    #endregion
}

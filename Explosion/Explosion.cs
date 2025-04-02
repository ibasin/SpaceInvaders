using Godot;

// ReSharper disable once CheckNamespace
public partial class Explosion : Area2D
{
    #region Overrides
    public override void _Ready()
	{
	}
    public override void _Process(double delta)
	{
        if (!Animation.IsPlaying()) QueueFree();
	}
    #endregion

    #region Methods
    public void Start(Vector2 location)
    {
        Position = location;
        Animation = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        Animation.Play();
    }
    #endregion
    #region Properties
    public AnimatedSprite2D Animation { get; protected set; }
    #endregion
}

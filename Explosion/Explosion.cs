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
        ExplosionCooldown -= delta;
        if (ExplosionCooldown <= 0 ) QueueFree();
	}
    #endregion

    #region Methods
    public void Start(Vector2 location)
    {
        Position = location;
        var animation = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        animation.Play();
    }
    #endregion

    #region Properties
    public double ExplosionCooldown { get; protected set; } = 2;
    #endregion
}

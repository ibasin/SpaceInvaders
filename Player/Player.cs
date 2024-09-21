using Godot;

// ReSharper disable once CheckNamespace
public partial class Player : Area2D
{
	#region Overrides
	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size;
	}
    public override void _Process(double delta)
	{
		ShootingCooldown -= delta;
        
        Vector2 velocity = Vector2.Zero;
		if (Input.IsActionPressed("MoveRight")) velocity = Vector2.Right * 500;
		if (Input.IsActionPressed("MoveLeft")) velocity = Vector2.Left * 500;
        if (Input.IsActionJustPressed("Shoot") && ShootingCooldown <= 0)
        {
            Main.Current.PlayMissileLaunchSound();
            
            var missile = MissileScene.Instantiate<Missile>();

            var playerSprite = GetNode<Sprite2D>("Sprite2D");
            var playerSize = playerSprite.Texture.GetSize() * playerSprite.Transform.Scale;

            var missileSprite = missile.GetNode<Sprite2D>("Sprite2D");
            var missileSize = missileSprite.Texture.GetSize() * missileSprite.Transform.Scale;

            missile.Start(new Vector2(Position.X, Position.Y - playerSize.Y / 2 - missileSize.Y / 2));
            AddSibling(missile);

            ShootingCooldown = 1;
        }

        Position += velocity * (float)delta;
		Position = new Vector2(Mathf.Clamp(Position.X, 0, ScreenSize.X), Position.Y);
	}
    #endregion

    #region Methods
    public void Start(Vector2 position)
    {
        Position = position;
        Show();
        GetNode<CollisionShape2D>("CollisionShape2D").Disabled = false;
    }
    #endregion

    #region Properties
    public double ShootingCooldown { get; protected set; }
    
    public Vector2 ScreenSize { get; protected set; } 
    [Export] PackedScene MissileScene { get; set; }
	#endregion
}

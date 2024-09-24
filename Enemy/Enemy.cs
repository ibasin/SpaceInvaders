using System;
using Godot;

// ReSharper disable once CheckNamespace
public partial class Enemy : Area2D
{
    #region Overrides
    public override void _Ready()
    {
        ScreenSize = GetViewportRect().Size;
    }

    public override void _Process(double delta)
    {
        ShootingCooldown -= delta;
        if (ShootingCooldown <= 0 && Random.Shared.NextSingle() < 0.2 * delta)
        {
            Main.Current.PlayMissileLaunchSound();

            var missile = MissileScene.Instantiate<Missile>();

            var enemySprite = GetNode<Sprite2D>("Sprite2D");
            var enemySize = enemySprite.Texture.GetSize() * enemySprite.Transform.Scale;

            var missileSprite = missile.GetNode<Sprite2D>("Sprite2D");
            var missileSize = missileSprite.Texture.GetSize() * missileSprite.Transform.Scale;

            missile.Start(new Vector2(Position.X, Position.Y + enemySize.Y/2 + missileSize.Y/2 + 10), false);
            AddSibling(missile);

            ShootingCooldown = 1;
        }

        ActionCooldown -= delta;
        if (ActionCooldown <= 0)
        {
            var directionAngle = Random.Shared.NextSingle() * MathF.PI + 1.5f * MathF.PI;
            Velocity = new Vector2(MathF.Sin(directionAngle), MathF.Cos(directionAngle)) * (Random.Shared.NextSingle()*50 + 75);

            ActionCooldown = Random.Shared.NextDouble() * 0.5 + 0.5;
        }

        Position += Velocity * (float)delta;
        Position = new Vector2(Mathf.Clamp(Position.X, 0, ScreenSize.X), Position.Y);
    }
    #endregion

    #region Methods
    public void Start(Vector2 position)
    {
        Position = position;
    }
    public void OnScreenExited()
    {
        QueueFree();
        Main.Current.FinishGame();
    }
    public void OnAreaEntered(Area2D other)
    {
        QueueFree();
        Main.Current.GetNode<HUD>("HUD").EnemiesKilled++;

        if (!other.IsQueuedForDeletion())
        {
            if (other is Enemy)
            {
                Main.Current.PlayExplodeAnimationAtLocation((Position + other.Position)/2);
                Main.Current.PlayExplosionSound();
                Main.Current.GetNode<HUD>("HUD").EnemiesKilled++;
                other.QueueFree();
            }
            else if (other is Player)
            {
                if (other.Visible)
                {
                    Main.Current.PlayExplodeAnimationAtLocation(other.Position);
                    Main.Current.PlayMissileExplosionSound();
                    Main.Current.FinishGame();
                }
            }
            else
            {
                Main.Current.PlayExplodeAnimationAtLocation(Position); //if we collided with a missile, we explode
                Main.Current.PlayExplosionSound();
                other.QueueFree();
            }
        }
    }
    #endregion

    #region Properties
    public double ActionCooldown { get; protected set; }
    public double ShootingCooldown { get; protected set; }
    public Vector2 ScreenSize { get; protected set; }
    public Vector2 Velocity { get; protected set; }

    [Export] PackedScene MissileScene { get; set; }
    #endregion
}

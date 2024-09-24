using System;
using Godot;

// ReSharper disable once CheckNamespace
public partial class Missile : Area2D
{
    #region Overrides
    public override void _Ready()
    {
        
    }
    public override void _Process(double delta)
    {
        var velocity = Direction * 700;
        Position += velocity * (float)delta;
    }
    #endregion

    #region Methods
    public void OnScreenExited()
    {
        QueueFree();
    }
    public void OnAreaEntered(Area2D other)
    {
        QueueFree();
        if (!other.IsQueuedForDeletion())
        {
            if (other is Enemy)
            {
                Main.Current.PlayExplodeAnimationAtLocation(other.Position);
                Main.Current.PlayMissileExplosionSound();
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
                Main.Current.PlayExplodeAnimationAtLocation(other.Position);
                Main.Current.PlayMissileExplosionSound();
                other.QueueFree();
            }
        }
    }
    public void Start(Vector2 position, bool isGoingUp = true)
    {
        Position = position;
        if (isGoingUp)
        {
            Direction = Vector2.Up;
        }
        else
        {
            Direction = Vector2.Down;
            Rotation += MathF.PI;
        }
    }
    #endregion

    #region Properties
    public Vector2 Direction { get; protected set; }
    #endregion
}

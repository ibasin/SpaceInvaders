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
        var explosionSound = new AudioStreamPlayer();
        var stream = GD.Load<AudioStream>("res://Assets/explosion.wav");
        explosionSound.Stream = stream;
        explosionSound.VolumeDb = 1;
        explosionSound.PitchScale = 1;
        Main.Current.AddChild(explosionSound);
        explosionSound.Play();
        
        QueueFree();
        if (!other.IsQueuedForDeletion())
        {
            if (other is Enemy) Main.Current.GetNode<HUD>("HUD").EnemiesKilled++;
            if (other is Player) Main.Current.FinishGame();
            other.QueueFree();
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

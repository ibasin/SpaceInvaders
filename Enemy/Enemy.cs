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
        ActionCooldown -= delta;
        if (ActionCooldown <= 0)
        {
            var directionAngle = Random.Shared.NextSingle() * MathF.PI + 1.5f * MathF.PI;
            Velocity = new Vector2(MathF.Sin(directionAngle), MathF.Cos(directionAngle)) * 100;

            ActionCooldown = 0.75;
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
    #endregion

    #region Properties
    public double ActionCooldown { get; set; }
    public Vector2 ScreenSize { get; protected set; }
    public Vector2 Velocity { get; protected set; }
    #endregion
}

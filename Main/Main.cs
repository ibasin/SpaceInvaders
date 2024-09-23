using System;
using Godot;

// ReSharper disable once CheckNamespace
public partial class Main : Node
{
    #region Overrides
    public override void _Ready()
	{
        Current = this;
        Player = GetNode<Player>("Player");
        ScreenSize = Player.GetViewportRect().Size;
        StartNewGame();
	}
    public override void _Process(double delta)
	{
        EnemySpawnCooldown -= delta;
        if (EnemySpawnCooldown <= 0)
        {
            CreateEnemy();
            EnemySpawnCooldown = 3.5;
        }

        if (GameFinished)
        {
            if (Input.IsActionJustPressed("Restart")) StartNewGame();
        }

    }
    #endregion

    #region Methods
    public void PlayExplodeAnimationAtLocation(Vector2 location)
    {
        var explosion = ExplosionAnimationScene.Instantiate<Explosion>();
        explosion.Start(location);
        AddChild(explosion);
    }
    public void PlayFailureSound()
    {
        GetNode<AudioStreamPlayer>("FailureSound").Play();
    }
    public void PlayMissileLaunchSound()
    {
        GetNode<AudioStreamPlayer>("MissileLaunchSound").Play();
    }
    public void PlayMissileExplosionSound()
    {
        GetNode<AudioStreamPlayer>("MissileExplosionSound").Play();
    }
    public void PlayExplosionSound()
    {
        GetNode<AudioStreamPlayer>("ExplosionSound").Play();
    }
    public void PlayLaunchSequenceSound()
    {
        GetNode<AudioStreamPlayer>("LaunchSequenceSound").Play();
    }
    public void StartNewGame()
    {
        DeleteAllEnemies();
        EnemyCounter = 0;
        
        PlayLaunchSequenceSound();
        
        var player = GetNode<Player>("Player");
        player.Visible = true;
        GameFinished = false;
        GetNode<HUD>("HUD").ResetGameOverMessage();

        var screenSize = player.GetViewportRect().Size;
        var playerSprite = player.GetNode<Sprite2D>("Sprite2D");
        var playerSize = playerSprite.Texture.GetSize() * playerSprite.Transform.Scale;

        var x = screenSize.X / 2;
        var y = screenSize.Y - playerSize.Y;

        player.Start(new Vector2(x, y));

        EnemySpawnCooldown = 3 - EnemyCounter * 0.05;
    }
    public void DeleteAllEnemies()
    {
        var children = GetChildren();
        foreach (var child in children)
        {
            if (child is Enemy || child is Missile) child.QueueFree();
        }
    }
    public void FinishGame()
    {
        if (!GameFinished)
        {
            GameFinished = true;
            GetNode<Player>("Player").Visible = false;
            GetNode<HUD>("HUD").ShowGameOverMessage();
            PlayFailureSound();
        }
    }
    public void CreateEnemy()
    {
        var enemy = EnemyScene.Instantiate<Enemy>();
        var enemySprite = enemy.GetNode<Sprite2D>("Sprite2D");
        var enemySize = enemySprite.Texture.GetSize() * enemySprite.Transform.Scale;
        enemy.Start(new Vector2(Random.Shared.NextSingle() * ScreenSize.X, enemySize.Y));
        AddChild(enemy);
    }
    #endregion

    #region Properties
    public static Main Current { get; protected set; }
    public bool GameFinished { get; protected set; }

    public Vector2 ScreenSize { get; protected set; }
    public Player Player { get; protected set; }
    public double EnemySpawnCooldown {get; protected set; }
    public int EnemyCounter { get; protected set; }

    [Export] PackedScene EnemyScene { get; set; }
    [Export] PackedScene ExplosionAnimationScene { get; set; }
    #endregion
}

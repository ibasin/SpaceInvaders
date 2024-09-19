using Godot;

// ReSharper disable once CheckNamespace
public partial class Main : Node
{
    #region Methods
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
        StartNewGame();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public void StartNewGame()
    {
        var player = GetNode<Player>("Player");

        var screenSize = player.GetViewportRect().Size;
        var playerSprite = player.GetNode<Sprite2D>("Sprite2D");
        var playerSize = playerSprite.Texture.GetSize() * playerSprite.Transform.Scale;

        var x = screenSize.X / 2;
        var y = screenSize.Y - playerSize.Y;

        player.Start(new Vector2(x, y));
    }
    #endregion

    #region Properties

    #endregion
}

using Godot;

// ReSharper disable once CheckNamespace
public partial class HUD : CanvasLayer
{
    #region Overrides
    public override void _Ready()
    {
    }
    public override void _Process(double delta)
    {
        var scoreLabel = GetNode<Label>("Score");
        scoreLabel.Text = $"Enemies Killed: {EnemiesKilled}";
    }
    #endregion

    #region Methods
    public void ShowGameOverMessage()
    {
        var messageLabel = GetNode<Label>("Message");
        messageLabel.Text = $"Game Over. You killed {EnemiesKilled} enemies!";
    }
    #endregion

    #region Properties
    public int EnemiesKilled { get; set; }
    #endregion
}

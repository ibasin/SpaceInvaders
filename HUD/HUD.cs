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
        messageLabel.Text = $"Game Over. You killed {EnemiesKilled} enemies!\nPress R to Restart the game.";
        ScoreVisible = false;
    }
    public void ResetGameOverMessage()
    {
        var messageLabel = GetNode<Label>("Message");
        messageLabel.Text = "";
        
        ScoreVisible = true;
        EnemiesKilled = 0;
    }
    #endregion

    #region Properties
    public bool ScoreVisible
    {
        get
        {
            return GetNode<Label>("Score").Visible;
        }
        set
        {
            GetNode<Label>("Score").Visible = value;
        }
    }
    public int EnemiesKilled { get; set; }
    #endregion
}

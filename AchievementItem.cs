using Godot;

public partial class AchievementItem : HBoxContainer
{
    private Achievement _achievement;

    [Export] private Label Title;
    [Export] private Label Progress;
    [Export] private Button ClaimBtn;

    public void Setup(Achievement a)
    {
        _achievement = a;
        UpdateUI();
        ClaimBtn.Pressed += OnClaimPressed;
    }

    public void UpdateUI()
    {
        var stage = _achievement.Stages[_achievement.CurrentStageIndex];
        Title.Text = $"{_achievement.Title}";
        Progress.Text = $"{_achievement.ProgressGetter()}/{stage.Requirement}";
        ClaimBtn.Disabled = !_achievement.CanClaim();
        ClaimBtn.Text = $"N${stage.Reward}";
    }

    private void OnClaimPressed()
    {
        if (!_achievement.CanClaim()) return;

        _achievement.Claim();
        UpdateUI();
    }
}
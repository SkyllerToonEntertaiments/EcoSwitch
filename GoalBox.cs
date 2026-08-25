using Godot;

public partial class GoalBox : Control
{
    [Export] private VBoxContainer List;
    [Export] private PackedScene AchievementItemScene;

    public override void _Ready()
    {
        PopulateAchievements();
    }

    private void PopulateAchievements()
    {
        foreach (var ach in AchievementManager.Instance.Achievements)
        {
            var item = AchievementItemScene.Instantiate<AchievementItem>();
            List.AddChild(item);
            item.Setup(ach);

            AchievementManager.Instance.Items.Add(item);
        }
    }

    public override void _ExitTree()
    {
        for (int i = AchievementManager.Instance.Items.Count - 1; i >= 0; i--)
        {
            var item = AchievementManager.Instance.Items[i];
            if (!GodotObject.IsInstanceValid(item))
            {
                AchievementManager.Instance.Items.RemoveAt(i);
                continue;
            }

            AchievementManager.Instance.Items.RemoveAt(i);
        }
    }

    private void OnBackPressed() { Visible = false; }

    private async void OpenGoalBox()
    {
        AchievementManager.Instance.RefreshAll();
        Animations.Instance.AnimPlay("OpenGoalBox");
        await ToSignal(GetTree().CreateTimer(0.1f), "timeout");
        Visible = true;
    }
}

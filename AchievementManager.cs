using Godot;
using System.Collections.Generic;

public partial class AchievementManager : Node
{
    public static AchievementManager Instance { get; private set; }
    public List<Achievement> Achievements = new List<Achievement>();
    public List<AchievementItem> Items { get; private set; } = new();

    public override void _Ready()
    {
        Instance = this;
        CreateAchievements();
        LoadAchievementProgress();
    }

    private void CreateAchievements()
    {
        // High Score
        var highScore = new Achievement(
            "EXPLORER - SCORE:",
            "Alcance marcos no HighScore",
            () => Globals.highScore
        );

        int[] hsReq = { 500, 1000, 1500, 2000, 3000, 4000, 5000, 6000, 8000, 10000, 20000, 30000, 40000, 50000, 60000, 70000, 80000, 90000, 100000 };
        int[] hsReward = { 100, 200, 300, 400, 500, 600, 700, 800, 900, 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1000, 2000 };

        for (int i = 0; i < hsReq.Length; i++)
            highScore.Stages.Add(new AchievementStage(hsReq[i], hsReward[i]));

        Achievements.Add(highScore);

        // High Notes
        var notesRun = new Achievement(
            "SINGER - NOTES:",
            "Colete notas em uma única corrida",
            () => Globals.highNotes
        );

        int[] nReq = { 50, 100, 150, 200, 300, 400, 500, 600, 800, 1000 };

        for (int i = 0; i < nReq.Length; i++)
            notesRun.Stages.Add(new AchievementStage(nReq[i], nReq[i]));

        Achievements.Add(notesRun);

        // Unlock Animals
        var unlockanimals = new Achievement(
            "UNLOCKER - ANIMALS:",
            "Desbloqueie novos animais",
            () => Globals.unlock
        );

        int[] uaReq = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        int[] uaReward = { 50, 100, 150, 200, 250, 300, 350, 400, 450, 500 };

        for (int i = 0; i < uaReq.Length; i++)
            unlockanimals.Stages.Add(new AchievementStage(uaReq[i], uaReward[i]));
        
        Achievements.Add(unlockanimals);
    }

    public void RefreshAll()
    {
        for (int i = Items.Count - 1; i >= 0; i--)
        {
            var item = Items[i];

            if (!GodotObject.IsInstanceValid(item))
            {
                Items.RemoveAt(i);
                continue;
            }

            if (item.IsInsideTree())
                item.UpdateUI();
        }
    }

    public bool HasAnyClaimableReward()
    {
        foreach (var ach in Achievements)
        {
            if (ach.CanClaim())
                return true;
        }
        return false;
    }

    public void SaveAchievementProgress()
    {
        List<string> claimedStages = new();
        foreach (var ach in Achievements)
        {
            foreach (var stage in ach.Stages)
            {
                claimedStages.Add(stage.Claimed ? "1" : "0");
            }
        }

        Globals.achievements = string.Join(",", claimedStages);
        TitleScreen.UpdateGame();
    }

    public void LoadAchievementProgress()
    {
        if (string.IsNullOrEmpty(Globals.achievements)) 
            return;

        var parts = Globals.achievements.Split(",");
        int idx = 0;

        foreach (var ach in Achievements)
        {
            for (int i = 0; i < ach.Stages.Count; i++)
            {
                ach.Stages[i].Claimed = idx < parts.Length && parts[idx] == "1";
                idx++;
            }
        }
    }
}
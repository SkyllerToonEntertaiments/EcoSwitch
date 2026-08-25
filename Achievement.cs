using System;
using System.Collections.Generic;

[Serializable]
public class AchievementStage
{
    public int Requirement, Reward;
    public bool Claimed;
    public AchievementStage(int req, int reward)
    {
        Requirement = req;
        Reward = reward;
        Claimed = false;
    }
}

public class Achievement
{
    public string Title;
    public string Description;
    public Func<int> ProgressGetter;
    public List<AchievementStage> Stages = new();
    public int CurrentStageIndex => GetCurrentStageIndex();

    public Achievement(string title, string description, Func<int> getter)
    {
        Title = title;
        Description = description;
        ProgressGetter = getter;
    }

    private int GetCurrentStageIndex()
    {
        int progress = ProgressGetter();

        for (int i = 0; i < Stages.Count; i++)
        {
            if (!Stages[i].Claimed && progress >= Stages[i].Requirement)
                return i;
        }

        for (int i = 0; i < Stages.Count; i++)
        {
            if (progress < Stages[i].Requirement)
                return i;
        }

        return Stages.Count - 1;
    }

    public bool CanClaim()
    {
        int idx = CurrentStageIndex;

        if (idx < 0 || idx >= Stages.Count)
            return false;
            
        var stage = Stages[idx];
        return !stage.Claimed && ProgressGetter() >= stage.Requirement;
    }

    public void Claim()
    {
        var stage = Stages[CurrentStageIndex];

        if (stage.Claimed)
            return;
        
        if (ProgressGetter() >= stage.Requirement)
        {
            stage.Claimed = true;
            Globals.totalNotes += stage.Reward;
            AchievementManager.Instance.SaveAchievementProgress();
            TitleScreen.Instance.UpdateLanguage();
            SaveManager.Instance.SaveLocalData();
        }
    }
}
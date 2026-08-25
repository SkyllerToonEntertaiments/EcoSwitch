using Godot;
using System;
using System.IO;

public partial class SaveManager : Node
{
    public static SaveManager Instance;
    private string LocalSavePath => Path.Combine(OS.GetUserDataDir(), "savegame.save");

    public override void _Ready()
    {
        Instance = this;

        try
        {
            LoadLocalData();

            if (Godot.FileAccess.FileExists(LocalSavePath))
            {
                if (AchievementManager.Instance != null)
                    AchievementManager.Instance.LoadAchievementProgress();
            }
        }
        catch (Exception ex)
        {
            GD.PrintErr($"⚠️ Falha ao carregar dados locais: {ex.Message}");
        }   
    }

    private void LoadLocalData()
    {
        if (!Godot.FileAccess.FileExists(LocalSavePath))
            return;
        
        var cfg = new ConfigFile();
        var err = cfg.Load(LocalSavePath);
        if (err != Error.Ok)
            return;

        Globals.language = (string)cfg.GetValue("player", "language", "EN");
        Globals.nickname = (string)cfg.GetValue("player", "nickname", "");
        Globals.highScore = (int)cfg.GetValue("player", "high_score", 0);
        Globals.highNotes = (int)cfg.GetValue("player", "high_notes", 0);
        Globals.totalNotes = (int)cfg.GetValue("player", "total_notes", 0);
        Globals.flyes = (int)cfg.GetValue("player", "butterfly", 0);
        Globals.unlock = (int)cfg.GetValue("player", "unlock", 0);
        Globals.begins = (int)cfg.GetValue("player", "begins", 0);
        Globals.team = (int[])cfg.GetValue("player", "team", new int[] { 0, 0, 0 });
        Globals.totemLevel = (int)cfg.GetValue("player", "totem_level", 1);
        Globals.scorex2Level = (int)cfg.GetValue("player", "scorex2_level", 1);
        Globals.dragonflyLevel = (int)cfg.GetValue("player", "dragonfly_level", 1);
        Globals.owltimelevel = (int)cfg.GetValue("player", "owltime_level", 1);
        Globals.sound = (bool)cfg.GetValue("player", "sound", true);
        Globals.deer = (bool)cfg.GetValue("player", "deer", false);
        Globals.squirrel = (bool)cfg.GetValue("player", "squirrel", false);
        Globals.bird = (bool)cfg.GetValue("player", "bird", false);
        Globals.frog = (bool)cfg.GetValue("player", "frog", false);
        Globals.achievements = (string)cfg.GetValue("player", "achievements", "");
        Globals.tutorials = (string)cfg.GetValue("player", "tutorials", "");
    }

    public void SaveLocalData()
    {
        var cfg = new ConfigFile();

        if (Godot.FileAccess.FileExists(LocalSavePath))
            cfg.Load(LocalSavePath);

        cfg.SetValue("player", "language", Globals.language);
        cfg.SetValue("player", "nickname", Globals.nickname);
        cfg.SetValue("player", "high_score", Globals.highScore);
        cfg.SetValue("player", "high_notes", Globals.highNotes);
        cfg.SetValue("player", "total_notes", Globals.totalNotes);
        cfg.SetValue("player", "butterfly", Globals.flyes);
        cfg.SetValue("player", "unlock", Globals.unlock);
        cfg.SetValue("player", "begins", Globals.begins);
        cfg.SetValue("player", "team", Globals.team);
        cfg.SetValue("player", "totem_level", Globals.totemLevel);
        cfg.SetValue("player", "scorex2_level", Globals.scorex2Level);
        cfg.SetValue("player", "dragonfly_level", Globals.dragonflyLevel);
        cfg.SetValue("player", "owltime_level", Globals.owltimelevel);
        cfg.SetValue("player", "sound", Globals.sound);
        cfg.SetValue("player", "deer", Globals.deer);
        cfg.SetValue("player", "squirrel", Globals.squirrel);
        cfg.SetValue("player", "bird", Globals.bird);
        cfg.SetValue("player", "frog", Globals.frog);
        cfg.SetValue("player", "achievements", Globals.achievements);
        cfg.SetValue("player", "tutorials", Globals.tutorials);
        cfg.Save(LocalSavePath);
    }

    private void UpdateUI()
    {
        TitleScreen.Instance.UpdateLanguage();
        TitleScreen.UpdateGame();
    }

    public void ClearLocalSave()
    {
        try
        {
            if (System.IO.File.Exists(LocalSavePath))
            {
                System.IO.File.Delete(LocalSavePath);
                GD.Print("🧹 Save local deletado!");
            }
        }
        catch (Exception e)
        {
            GD.PrintErr("Erro ao apagar save local: " + e.Message);
        }
    }
}
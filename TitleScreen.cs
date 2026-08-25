using System.Linq;
using System.Collections.Generic;
using Godot;

public partial class TitleScreen : Control
{
    [Export] private Label _totalNotesLabel, _highScoreLabel; // Labels;
    [Export] private Sprite2D verific3; // Sprite2Ds;
    [Export] private VBoxContainer logobox, mainbox, optionsbox, cavebox, teambox; // VboxContainers;
    [Export] private HBoxContainer goalbox;  // HboxContainers;
    [Export] private Button start, options, quit, team, cave; // Main Buttons;
    [Export] private Button sound, english, back; // Options Buttons;
    [Export] private Button goalback; // Secondary Buttons;
    [Export] private Button powerups, itens, animals, incaveback; // Cave Buttons;
    [Export] private Button totem, scorex2, dragonfly, owltime, powerupsback; // PowerUps Buttons;
    [Export] private Button butterfly, itensback; // Itens Buttons;
    [Export] private Button animalsdeer, animalssquirrel, animalsbird, animalsfrog, animalsback; // Animals Buttons;
    [Export] private Button one, two, three, inteamback; // Team Buttons;
    [Export] private Button deer, squirrel, bird, frog, remove, chooseback; // TeamChoose Buttons;
    [Export] private AudioStreamPlayer titlesfx, pressedsfx; // Sounds;
    public static TitleScreen Instance { get; private set; }
    private bool logged = false, request = false;

    public override void _Ready()
    {
        Instance = this;
        UpdateLanguage();
    }

    public override void _Process(double delta)
    {
        if (AchievementManager.Instance.HasAnyClaimableReward() && !verific3.Visible) verific3.Visible = true;
        if (!AchievementManager.Instance.HasAnyClaimableReward() && verific3.Visible) verific3.Visible = false;

        if (!Globals.game)
            Visible = true;
        else
            Visible = false;

        if (!Globals.sound || Globals.game) 
            titlesfx.StreamPaused = true;
        else
        {
            if (titlesfx.StreamPaused) titlesfx.StreamPaused = false;
            else if (!titlesfx.Playing) titlesfx.Play();
        }

        if (Globals.language == "EN")
        {
            string[] names = { "EMPTY", "DEER", "SQUIRREL", "BIRD", "FROG" };
            Button[] labels = { one, two, three };

            for (int i = 0; i < labels.Length; i++)
            {
                int teamId = Globals.team[i];
                labels[i].Text = $"{i + 1}- {names[teamId]}";
            }
        }
        else if (Globals.language == "BR")
        {
            string[] names = { "VAZIO", "CORÇA", "ESQUILO", "PÁSSARO", "SAPO" };
            Button[] labels = { one, two, three };

            for (int i = 0; i < labels.Length; i++)
            {
                int teamId = Globals.team[i];
                labels[i].Text = $"{i + 1}- {names[teamId]}";
            }
        }

        var animals = new (int id, Control node, bool isEnabled)[]
        {
            (1, deer, Globals.deer),
            (2, squirrel, Globals.squirrel),
            (3, bird, Globals.bird),
            (4, frog, Globals.frog)
        };

        foreach (var (id, node, isEnabled) in animals)
        {
            node.Visible = isEnabled && !Globals.team.Contains(id);
        }
    }

    private void OnStartPressed()
    {
        if (Globals.begins < 1) Globals.begins = 1;
        Globals.game = true;
    }

    private void OnExitPressed()
    {
        SaveManager.Instance.SaveLocalData();
        GetTree().Quit();
    }

    public void HideMainMenu()
    {
        mainbox.Visible = false; teambox.Visible = false; cavebox.Visible = false; 
        logobox.Visible = false; goalbox.Visible = false;
    }

    private async void ShowMainMenu()
    {
        Animations.Instance.AnimPlay("OpenMainMenu");
        await ToSignal(GetTree().CreateTimer(0.1f), "timeout");
        mainbox.Visible = true; teambox.Visible = true; cavebox.Visible = true; 
        logobox.Visible = true; goalbox.Visible = true;
    }

    private void PressedPlay() { if (Globals.sound) pressedsfx.Play(); }

    public static void UpdateGame() 
    {
        SaveManager.Instance.SaveLocalData(); 
    }
    
    public void UpdateLanguage()
    {
        var L = LanguageManager.Instance;

        var map = new Dictionary<Button, string>
        {
            { english, "LANG" },
            { start, "START" },
            { options, "OPTIONS" },
            { quit, "EXIT" },
            { team, "TEAM" },
            { cave, "CAVE" },
            { back, "BACK" },
            { incaveback, "BACK" },
            { inteamback, "BACK" },
            { chooseback, "BACK" },
            { powerupsback, "BACK" },
            { itensback, "BACK" },
            { animalsback, "BACK" },
            { powerups, "POWERUPS" },
            { animals, "ANIMALS" },
            { itens, "ITEMS" },
            { deer, "ANIMAL_DEER" },
            { squirrel, "ANIMAL_SQUIRREL" },
            { bird, "ANIMAL_BIRD" },
            { frog, "ANIMAL_FROG" },
            { remove, "REMOVE" },
            { sound, "SOUND" },
            { goalback, "BACK" },
        };

        foreach (var pair in map)
            pair.Key.Text = L.T(pair.Value);

        string[] animalKeys = { "ANIMAL_DEER", "ANIMAL_SQUIRREL", "ANIMAL_BIRD", "ANIMAL_FROG" };
        bool[] unlockedAnimals = { Globals.deer, Globals.squirrel, Globals.bird, Globals.frog };
        Button[] labels = { animalsdeer, animalssquirrel, animalsbird, animalsfrog };

        for (int i = 0; i < labels.Length; i++)
        {
            labels[i].Text = unlockedAnimals[i]
                ? L.T("UNLOCKED")
                : $"{L.T(animalKeys[i])} - N${800 * Globals.unlock}";
        }

        totem.Text = FormatUpgrade("TOTEM", Globals.totemLevel, 800);
        scorex2.Text = FormatUpgrade("SCOREX2", Globals.scorex2Level, 800);
        dragonfly.Text = FormatUpgrade(L.T("DRAGONFLY"), Globals.dragonflyLevel, 800);
        owltime.Text = FormatUpgrade(L.T("OWL"), Globals.owltimelevel, 800);

        butterfly.Text = $"{L.T("BUTTERFLY")} - N$400 ({Globals.flyes})";

        if (_highScoreLabel != null) _highScoreLabel.Text = Globals.highScore.ToString("D6");
        if (_totalNotesLabel != null) _totalNotesLabel.Text = Globals.totalNotes.ToString("D2");
    }

    private string FormatUpgrade(string name, int level, int price)
    {
        return level < 6
            ? $"{name} LV{level}- N${price * level}"
            : $"{name} LV MAX";
    }
}
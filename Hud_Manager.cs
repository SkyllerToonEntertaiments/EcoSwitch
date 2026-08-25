using Godot;
using System.Collections.Generic;

public partial class Hud_Manager : CanvasLayer
{
    private const double SCORE_INTERVAL = 0.1;
    [Export] private Label _scoreCounter, scoreunity, _noteCounter, _flyesCounter;
    [Export] private BoxContainer _noteHud, _flyesHud;
    [Export] private BoxContainer totemHud, scorex2Hud, dragonflyHud, owltimeHud;
    [Export] private Timer _noteTimer, _flyesTimer;
    [Export] private Timer _totemTimer, _scorex2Timer, _dragonflyTimer, _owltimeTimer;
    [Export] private Label _totemCounter, _scorex2Counter, _dragonflyCounter, _owltimeCounter;
    public static Hud_Manager Instance { get; private set; }
    private bool _wasRevived = false;
    private double _scoreTimer;
    private int _noteCache;

    private class PowerupData
    {
        public int Remaining;
        public int MaxTime;
        public BoxContainer Hud;
        public Label Counter;
        public Timer Timer;
        public System.Action OnEnd;
        public bool WasActive;
    }

    private Dictionary<string, PowerupData> _powerups;

    public override void _Ready()
    {
        Instance = this;
        _noteCache = Globals.note;
        SetupPowerups();
        UpdateLabels();
    }

    private void SetupPowerups()
    {
        _powerups = new Dictionary<string, PowerupData>
        {
            ["totem"] = new PowerupData
            {
                MaxTime = 10 + (Globals.totemLevel - 1) * 2,
                Hud = totemHud,
                Counter = _totemCounter,
                Timer = _totemTimer,
                OnEnd = () => Globals.totem = false
            },
            ["scorex2"] = new PowerupData
            {
                MaxTime = 10 + (Globals.scorex2Level - 1) * 2,
                Hud = scorex2Hud,
                Counter = _scorex2Counter,
                Timer = _scorex2Timer,
                OnEnd = () => Globals.scorex2 = false
            },
            ["dragonfly"] = new PowerupData
            {
                MaxTime = 10 + (Globals.dragonflyLevel - 1) * 2,
                Hud = dragonflyHud,
                Counter = _dragonflyCounter,
                Timer = _dragonflyTimer,
                OnEnd = () => Globals.dragonfly = false
            },
            ["owltime"] = new PowerupData
            {
                MaxTime = 10 + (Globals.owltimelevel - 1) * 2,
                Hud = owltimeHud,
                Counter = _owltimeCounter,
                Timer = _owltimeTimer,
                OnEnd = () => Globals.owltime = false
            }
        };

        foreach (var data in _powerups.Values)
            data.Remaining = data.MaxTime;
    }

    public override void _Process(double delta)
    {
        if (Globals.forget)
        {
            foreach (var p in _powerups.Values)
                p.Timer.Stop();
            return;
        }

        if (Globals.revive && !_wasRevived)
        {
            RestartActivePowerups();
            _wasRevived = true;
        }

        if (!Globals.revive)
            _wasRevived = false;

        UpdatePowerups();
        CheckNoteChange();
        HandleHudVisibility();
        UpdateScore(delta);
    }

    private void UpdatePowerups()
    {
        foreach (var (name, data) in _powerups)
        {
            bool active = name switch
            {
                "totem" => Globals.totem,
                "scorex2" => Globals.scorex2,
                "dragonfly" => Globals.dragonfly,
                "owltime" => Globals.owltime,
                _ => false
            };

            if (active && !data.WasActive)
            {
                data.Remaining = data.MaxTime;
                data.Hud.Visible = true;
                if (!data.Timer.IsStopped()) data.Timer.Stop();
                data.Timer.Start();
            }

            data.WasActive = active;
        }
    }

    private void RestartActivePowerups()
    {
        foreach (var (name, data) in _powerups)
        {
            bool active = name switch
            {
                "totem" => Globals.totem,
                "scorex2" => Globals.scorex2,
                "dragonfly" => Globals.dragonfly,
                "owltime" => Globals.owltime,
                _ => false
            };

            if (active)
            {
                data.Hud.Visible = true;

                if (data.Timer.IsStopped())
                    data.Timer.Start();
            }
        }
    }

    public void AddPowerupDuration(string name, int extraSeconds = 2)
    {
        if (!_powerups.ContainsKey(name))
            return;

        var data = _powerups[name];
        data.MaxTime += extraSeconds;
        data.Remaining = data.MaxTime;

        data.Counter.Text = data.Remaining.ToString("D2");

        switch (name)
        {
            case "totem":
                Globals.totemLevel++;
                break;
            case "scorex2":
                Globals.scorex2Level++;
                break;
            case "dragonfly":
                Globals.dragonflyLevel++;
                break;
            case "owltime":
                Globals.owltimelevel++;
                break;
        }

        SaveManager.Instance.SaveLocalData();
    }

    private void CheckNoteChange()
    {
        if (_noteCache == Globals.note) return;

        _noteCache = Globals.note;
        UpdateLabels();
        Globals.notehud = true;
    }

    private void HandleHudVisibility()
    {
        if (Globals.notehud || Globals.pause)
        {
            _noteHud.Visible = true;
            _noteTimer.Start();
            Globals.notehud = false;
        }

        if (Globals.lifehud || Globals.pause)
        {
            _flyesHud.Visible = true;
            _flyesTimer.Start();
            Globals.lifehud = false;
        }
    }

    private void UpdateScore(double delta)
    {
        if (Globals.pause || Globals.lockFlag || Globals.forget || Globals.animal == 0)
            return;

        _scoreTimer += delta;
        if (_scoreTimer < SCORE_INTERVAL) 
            return;

        _scoreTimer -= SCORE_INTERVAL;
        Globals.score += Globals.scorex2 ? Globals.scorex2count : Globals.scorecount;
        UpdateLabels();
    }

    private void UpdateLabels()
    {
        _noteCounter.Text = Globals.note.ToString("D2");
        _flyesCounter.Text = Globals.flyes.ToString("D2");
        _scoreCounter.Text = Globals.score.ToString("D4");

        scoreunity.Text = $"X{(Globals.scorex2 ? Globals.scorex2count : Globals.scorecount):D1}";

        foreach (var data in _powerups.Values)
            data.Counter.Text = data.Remaining.ToString("D2");
    }

    private void OnNoteTimerTimeout() => _noteHud.Visible = false;
    private void OnFlyesTimerTimeout() => _flyesHud.Visible = false;

    private void OnPowerupTimerTimeout(string name)
    {
        var data = _powerups[name];
        data.Remaining--;

        if (data.Remaining <= 0)
        {
            data.Hud.Visible = false;
            data.Remaining = data.MaxTime;
            data.OnEnd.Invoke();
            data.Timer.Stop();
        }

        UpdateLabels();
    }

    // === Sinais ===
    private void OnTotemTimerTimeout() => OnPowerupTimerTimeout("totem");
    private void OnScoreX2TimerTimeout() => OnPowerupTimerTimeout("scorex2");
    private void OnDragonflyTimerTimeout() => OnPowerupTimerTimeout("dragonfly");
    private void OnOwltimeTimerTimeout() => OnPowerupTimerTimeout("owltime");
}
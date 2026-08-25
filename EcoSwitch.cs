using Godot;
using System.Linq;

public partial class EcoSwitch : Node2D
{
    [Export] private AudioStreamPlayer _backSfx, _backSfx2;
    [Export] private CanvasLayer hud, sswitch;
    private int _lastDifficulty = -1;
    private bool _lastOwltime = false;

    public override void _Ready()
    {
        Globals.scorecount = 1;
        Globals.scorex2count = 2;
        Globals.switcher = false;
        Globals.pwactive = true;
        Globals.lockFlag = false;
        Globals.lifehud = true;
        Globals.notehud = true;
        Globals.control = true;
        Globals.scorex2 = false;
        Globals.dragonfly = false;
        Globals.totem = false;
        Globals.owltime = false;
        Globals.forget = false;
        Globals.pwcooldown = 20;
        Globals.score = 0;
        Globals.note = 0;
        Globals.life = 0;
        Globals.difficulty = 0;
        Globals.animal = Globals.team[0];
        for (int i = 0; i < Globals.animalslife.Length; i++)
        {
            Globals.animalslife[i] = 1;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Globals.game)
        {
            hud.Visible = true;
            sswitch.Visible = true;
            if (Globals.animal == 0 && Globals.team.Any(x => x != 0))
            {
                Globals.animal = Globals.team.First(x => x != 0);
            }
        }
        else
        {
            Globals.score = 0;
            hud.Visible = false;
            sswitch.Visible = false;
        }

        if (!Globals.sound || Globals.forget)
        {
            if (_backSfx != null && _backSfx.Playing)
                _backSfx.Stop();
            if (_backSfx2 != null && _backSfx2.Playing)
                _backSfx2.Stop();
        }
        else
        {
            if (!Globals.game)
            {
                if (_backSfx != null && !_backSfx.Playing)
                    _backSfx.Play();
                if (_backSfx2 != null && _backSfx2.Playing)
                    _backSfx2.Stop();
            }
            else
            {
                if (_backSfx2 != null && !_backSfx2.Playing)
                    _backSfx2.Play();
                if (_backSfx != null && _backSfx.Playing)
                    _backSfx.Stop();
            }
        }

        if (_lastDifficulty != Globals.difficulty || _lastOwltime != Globals.owltime)
            Acceleration();
    }

    public void Acceleration()
    {
        _lastDifficulty = Globals.difficulty;
        _lastOwltime = Globals.owltime;

        switch (Globals.difficulty)
        {
            case 0:
                if (Globals.owltime)
                    Engine.TimeScale = 0.5f;
                else
                    Engine.TimeScale = 1f;
                break;              
            case 1:
                if (Globals.owltime)
                    Engine.TimeScale = 0.75f;
                else
                    Engine.TimeScale = 1.25f;
                break;
            case 2:
                if (Globals.owltime)
                    Engine.TimeScale = 1f;
                else
                    Engine.TimeScale = 1.5f;
                break;
            case 3:
                if (Globals.owltime)
                    Engine.TimeScale = 1.25f;
                else
                    Engine.TimeScale = 1.75f;
                break;
            case 4:
                if (Globals.owltime)
                    Engine.TimeScale = 1.5f;
                else
                    Engine.TimeScale = 2f;
                break;    
            default:
                GD.PrintErr("Difficulty inválida: " + Globals.difficulty); break;
        }
    }
}

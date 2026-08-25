using Godot;
using System.Threading.Tasks;

public partial class GameOver : CanvasLayer
{
    [Export] private AudioStreamPlayer _gameoverSfx, _pressed;
    [Export] private Button restart, exit;
    private bool time = false;
    private int flyescounter = 1;
    private bool reviveUsed = false;


    public override async void _PhysicsProcess(double delta)
    {
        if (!Globals.forget || !Globals.sound)
        {
            _gameoverSfx.Stop();
        }
        else if (!_gameoverSfx.Playing && Globals.sound)
        {
            _gameoverSfx.Play();
        }

        if (time)
        {
            _ = timeover();
            time = false;
        }

        if (Globals.gameover)
        {
            Globals.totalNotes = Globals.totalNotes + Globals.note;
            if (Globals.score > Globals.highScore) Globals.highScore = Globals.score;
            if (Globals.note > Globals.highNotes) Globals.highNotes = Globals.note;
            time = true;
            Globals.forget = true;
            SaveManager.Instance.SaveLocalData();
        }          
    }

    public async Task timeover()
    {
        if (Globals.english)
        {
            restart.Text = $"BUTTERFLY- {flyescounter} ({Globals.flyes})";
            exit.Text = "QUIT";
        }
        else
        {
            restart.Text = $"BORBOLETA- {flyescounter} ({Globals.flyes})";
            exit.Text = "DESISTIR";
        }
        
        await ToSignal(GetTree().CreateTimer(1f), "timeout");
        Visible = true;
    }
    
    public async void OnRestartPressed()
    {
        if (Globals.sound)
            _pressed.Play();

        if (_pressed.Playing)
            await ToSignal(_pressed, "finished");

        if (Globals.flyes < flyescounter)
            return;

        Globals.flyes -= flyescounter;
        flyescounter = flyescounter * 2;
        
        for (int i = 0; i < Globals.animalslife.Length; i++)
        {
            Globals.animalslife[i] = 1;
        }

        Globals.totem = true;
        Globals.life += 1;

        if (Globals.totem && Globals.life >= 0)
        {
            Globals.forget = false;
            Globals.revive = true;
            SaveManager.Instance.SaveLocalData();
            Visible = false;
        }     
    }

    public async void OnQuitPressed()
    {
        Globals.difficulty = 0;
        
        if (Globals.sound)
            _pressed.Play();

        if (_pressed.Playing)
            await ToSignal(_pressed, "finished");

        Globals.game = false;
        
        GetTree().ChangeSceneToFile("res://EcoSwitch.tscn");
    }
}


using Godot;
using System.Threading.Tasks;

public partial class Menu : CanvasLayer
{
    [Export] private VBoxContainer holder, holder2;
    [Export] private AudioStreamPlayer opensfx, pressedsfx;
    [Export] private Button resume, options, sound, back, quit;

    public void Reference()
    {
        if (Globals.game && !Globals.forget && !Globals.pause)
        {
            if (!Visible)
                ShowMenu();
            else
                OnResumePressedAsync();
        }
    }

    private void ShowMenu()
    {
        if (Globals.english)
        {
            resume.Text = "RESUME";
            options.Text = "OPTIONS";
            sound.Text = "SOUND ON/OFF";
            back.Text = "BACK";
            quit.Text = "QUIT";
        }
        else
        {
            resume.Text = "RETOMAR";
            options.Text = "OPÇÕES";
            sound.Text = "SOM LIG/DES";
            back.Text = "VOLTAR";
            quit.Text = "SAIR";
        }

        Globals.pause = true;

        if (Globals.sound)
            opensfx?.Play();

        Visible = true;

        GetTree().Paused = true;
    }

    private async void OnResumePressedAsync()
    {
        Globals.pause = false;

        await PlayPressedSfxAsync();

        GetTree().Paused = false;
        Visible = false;
    }

    private async void OnOptionsPressedAsync()
    {
        await PlayPressedSfxAsync();

        if (holder2 != null)
        {
            holder2.Visible = true;
        }

        holder.Visible = false;
    }

    private async void OnSoundPressed()
    {
        if (Globals.sound)
        {
            Globals.sound = false;
        }
        else
        {
            Globals.sound = true;
            await PlayPressedSfxAsync();
        }
        
        SaveManager.Instance.SaveLocalData();
    }

    private async void OnBackPressedAsync()
    {
        await PlayPressedSfxAsync();

        if (holder2 != null)
            holder2.Visible = false;

        holder.Visible = true;
    }

    private async void OnQuitPressedAsync()
    {
        await PlayPressedSfxAsync();
        
        GetTree().Paused = false;
        Globals.control = false;
        Globals.pause = false;
        Globals.game = false;
        Globals.difficulty = 0;

        GetTree().ChangeSceneToFile("res://EcoSwitch.tscn");
    }

    private async Task PlayPressedSfxAsync()
    {
        if (Globals.sound && pressedsfx != null)
        {
            pressedsfx.Play();
            if (pressedsfx.Playing)
                await ToSignal(pressedsfx, "finished");
        }
    }
}

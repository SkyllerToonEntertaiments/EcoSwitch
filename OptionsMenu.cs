using Godot;

public partial class OptionsMenu : VBoxContainer
{
    private void OnSoundPressed()
    {   
        if (Globals.sound) Globals.sound = false; else Globals.sound = true;
        TitleScreen.Instance.UpdateLanguage();
        SaveManager.Instance.SaveLocalData();
    }

    private void OnLanguagePressed()
    {
        Globals.language = Globals.language == "BR" ? "EN" : "BR";
        LanguageManager.Instance.LoadLanguage(Globals.language);
        TitleScreen.Instance.UpdateLanguage();
    }

    private void OnBackPressed()
    {
        Visible = false;
    }
    
    private async void OpenOptionsMenu()
    {
        Animations.Instance.AnimPlay("OpenOptionsMenu");
        await ToSignal(GetTree().CreateTimer(0.1f), "timeout");
        Visible = true;
    }
}

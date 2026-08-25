using Godot;

public partial class InCaveBox : VBoxContainer
{
    [Export] private GridContainer powerupsbox, itensbox, animalsbox;

    private void OnCavePressed()
    {
        if (Globals.begins < 3) return;
        else if (Globals.begins == 3) Globals.begins = 4;

        TitleScreen.Instance.HideMainMenu();
        OpenInCaveBox();
    }

    private async void TryChooseCaveOption(string animname, GridContainer caveoption)
    {
        if (caveoption == animalsbox && Globals.begins == 4) Globals.begins = 5;

        TitleScreen.Instance.UpdateLanguage();
        Visible = false;
        Animations.Instance.AnimPlay(animname);
        await ToSignal(GetTree().CreateTimer(0.1f), "timeout");
        caveoption.Visible = true;
    }

    private void OnPowerUpsPressed() => TryChooseCaveOption("OpenPowerUpsBox", powerupsbox);
    private void OnItensPressed() => TryChooseCaveOption("OpenItensBox", itensbox);
    private void OnAnimalsPressed() => TryChooseCaveOption("OpenAnimalsBox", animalsbox);

    private void TryBackCaveOption(GridContainer caveoption)
    {
        if (caveoption == animalsbox && Globals.begins < 6) Globals.begins = 4;

        caveoption.Visible = false;
        OpenInCaveBox();
    }

    private void OnPowerUpsBackPressed() => TryBackCaveOption(powerupsbox);
    private void OnItensBackPressed() => TryBackCaveOption(itensbox);
    private void OnAnimalsBackPressed() => TryBackCaveOption(animalsbox);

    private void OnBackPressed() 
    { 
        if (Globals.begins < 6) Globals.begins = 3;
        Visible = false;
    }

    private async void OpenInCaveBox()
    {
        Animations.Instance.AnimPlay("OpenInCaveBox");
        await ToSignal(GetTree().CreateTimer(0.1f), "timeout");
        Visible = true;
    }
}

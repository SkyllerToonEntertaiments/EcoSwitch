using Godot;

public partial class InTeamBox : VBoxContainer
{
    [Export] private GridContainer teamchoosebox;
    [Export] private Button remove;
    private int choose = 0;

    private void OnTeamPressed()
    {
        if (Globals.begins < 6) return;
        else if (Globals.begins == 6) Globals.begins = 7;

        TitleScreen.Instance.HideMainMenu();
        OpenInTeamBox();
    }

    private async void TryChangeAnimal(int teamid)
    {
        if ((teamid == 1 || teamid == 2) && Globals.begins == 7) Globals.begins = 8;

        choose = teamid;
        remove.Visible = teamid != 0 && Globals.team[teamid] != 0;
        Visible = false;
        Animations.Instance.AnimPlay("OpenTeamChooseBox");
        await ToSignal(GetTree().CreateTimer(0.1f), "timeout");
        teamchoosebox.Visible = true;
    }

    private void OnOnePressed() => TryChangeAnimal(0);
    private void OnTwoPressed() => TryChangeAnimal(1);
    private void OnThreePressed() => TryChangeAnimal(2);

    private void TryChooseAnimal(int animalid)
    {
        if (Globals.begins == 8) Globals.begins = 9;

        Globals.team[choose] = animalid;

        if (choose == 0) Globals.animal = Globals.team[0];

        TitleScreen.Instance.UpdateLanguage();
        teamchoosebox.Visible = false;
        OpenInTeamBox();
    }

    private void OnRemovePressed() => TryChooseAnimal(0);
    private void OnDeerPressed() => TryChooseAnimal(1);
    private void OnSquirrelPressed() => TryChooseAnimal(2);
    private void OnBirdPressed() => TryChooseAnimal(3);
    private void OnFrogPressed()  => TryChooseAnimal(4);

    private void OnBackTeamChooseBoxPressed()
    {
        if (Globals.begins < 9) Globals.begins = 7;
        teamchoosebox.Visible = false;
        OpenInTeamBox();
    }

    private void OnBackPressed()
    {
        if (Globals.begins < 8) Globals.begins = 6;

        Visible = false;
        TitleScreen.UpdateGame();
    }

    private async void OpenInTeamBox()
    {
        Animations.Instance.AnimPlay("OpenInTeamBox");
        await ToSignal(GetTree().CreateTimer(0.1f), "timeout");
        Visible = true;
    }
}

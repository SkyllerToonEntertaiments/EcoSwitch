using Godot;

public partial class InitialChoose : CanvasLayer
{
    [Export] private AudioStreamPlayer pressedsfx;

    public override void _Process(double delta)
    {
        if (!Globals.game) return;

        if (Globals.animal == 0 && Globals.begins == 1)
        {
            Visible = true;
            Globals.pause = true;
            GetTree().Paused = true;
        }
    }

    private async void OnAnimalPressed(int animalId)
    {
        if (Globals.sound) pressedsfx.Play();
    
        Globals.animal = animalId;
        Globals.team[0] = animalId;

        Globals.deer = animalId == 1;
        Globals.squirrel = animalId == 2;
        Globals.bird = animalId == 3;
        Globals.frog = animalId == 4;

        Globals.begins = 2;
        SaveManager.Instance.SaveLocalData();
        Globals.pause = false;
        GetTree().Paused = false;
        QueueFree();
    }

    private void OnDeerPressed() => OnAnimalPressed(1);
    private void OnSquirrelPressed() => OnAnimalPressed(2);
    private void OnBirdPressed() => OnAnimalPressed(3);
    private void OnFrogPressed() => OnAnimalPressed(4);
}

using Godot;

public partial class AnimalsBox : GridContainer
{
    private void TryBuyAnimal(ref bool animal)
    {
        if (Globals.begins == 5) Globals.begins = 6;

        if (Globals.totalNotes < 800 * Globals.unlock || animal) return;

        Globals.totalNotes -= 800 * Globals.unlock;
        animal = true;
        Globals.unlock++;

        TitleScreen.Instance.UpdateLanguage();
        TitleScreen.UpdateGame();
    }
    private void OnDeerPressed() => TryBuyAnimal(ref Globals.deer);
    private void OnSquirrelPressed() => TryBuyAnimal(ref Globals.squirrel);
    private void OnBirdPressed() => TryBuyAnimal(ref Globals.bird);
    private void OnFrogPressed() => TryBuyAnimal(ref Globals.frog);
}

using Godot;

public partial class ItensBox : GridContainer
{
    private void TryBuyItem(ref int item, int cost, int amount)
    {
        if (Globals.totalNotes < cost) return;

        Globals.totalNotes -= cost;
        item += amount;

        TitleScreen.Instance.UpdateLanguage();
        TitleScreen.UpdateGame();
    }

    private void OnButterflyPressed() => TryBuyItem(ref Globals.flyes, 400, 1);
}

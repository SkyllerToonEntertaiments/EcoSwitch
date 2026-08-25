using Godot;

public partial class PowerUpsBox : GridContainer
{
    private void TryBuyPowerup(string id, ref int level, int costBase = 800, int maxLevel = 6)
    {
        if (Globals.totalNotes < costBase * level || level >= maxLevel) return;

        Globals.totalNotes -= costBase * level;
        Hud_Manager.Instance.AddPowerupDuration(id, 2);
        TitleScreen.Instance.UpdateLanguage();
        TitleScreen.UpdateGame();
    }

    private void OnTotemPressed() => TryBuyPowerup("totem", ref Globals.totemLevel);
    private void OnScoreX2Pressed() => TryBuyPowerup("scorex2", ref Globals.scorex2Level);
    private void OnDragonFlyPressed() => TryBuyPowerup("dragonfly", ref Globals.dragonflyLevel);
    private void OnOwlTimePressed() => TryBuyPowerup("owltime", ref Globals.owltimelevel);
}

using Godot;
using System;
using System.Linq;

public partial class TutorialBase : CanvasLayer
{
    [Export] public string TutorialId = "";
    [Export] private Label labels;
    private bool open = false;

    public override void _PhysicsProcess(double delta)
    {
        if (!Globals.game) return;
        if (!open) Load();

        if (Input.IsActionJustPressed("touch") && Visible && open)
        {
            RegisterAsCompleted();
            GetTree().Paused = false;
            Globals.pause = false;
            Visible = false;
            QueueFree();
        }
    }

    private void Load()
    {
        open = true;

        if (string.IsNullOrEmpty(TutorialId))
        {
            QueueFree();
            return;
        }

        if (WasCompleted())
        {
            QueueFree();
            return;
        }

        Visible = true;
        Globals.pause = true;
        GetTree().Paused = true;

        if (TutorialId == "A")
        {
            if (Globals.english) labels.Text = "TOTEM:\n BECOME INVINCIBLE!";
            else labels.Text = "TOTEM:\n FIQUE INVENCÍVEL!";
        }

        if (TutorialId == "B")
        {
            if (Globals.english) labels.Text = "SCOREX2:\n DOUBLES YOUR\n SCORE!";
            else labels.Text = "SCOREX2:\n DUPLICA SUA\n PONTUAÇÃO!";
        }

        if (TutorialId == "C")
        {
            if (Globals.english) labels.Text = "DRAGONFLY:\n COLLECTS THE\n NOTES FOR\n YOU!";
            else labels.Text = "LIBÉLULA:\n COLETA AS\n NOTAS PRA\n VOCÊ!";
        }

        if (TutorialId == "D")
        {
            if (Globals.english) labels.Text = "OWLTIME:\n EVERYTHING IN\n SLOW MOTION!";
            else labels.Text = "CORUJA:\n TUDO EM\n CÂMERA LENTA!";
        }

        if (TutorialId == "E")
        {
            if (Globals.english) labels.Text = "BEETLE:\n FORCE AN\n ANIMAL CHANGE!\n CHANGE ANIMALS\n TO SCARE\n IT AWAY!";
            else labels.Text = "BESOURO:\n FORÇA A TROCA\n DE ANIMAL!\n TROQUE DE\n ANIMAL PARA\n ESPANTAR ELE!";
        }

        if (TutorialId == "F")
        {
            if (Globals.english) labels.Text = "HUNTER ARROW:\n DODGE THEM!";
            else labels.Text = "FLECHA DE CAÇADOR:\n DESVIE DELAS!";
        }

        if (Globals.animal == 1 && TutorialId == "G")
        {
            if (Globals.english) labels.Text = "DEER UNLOCKED\n\"HEAVY JUMP\"\nJUMP IN ENEMIES!";
            else labels.Text = "CORÇA OBTIDA\n\"SALTO PESADO\"\nPULE EM INIMIGOS!";
        }

        if (Globals.animal == 2 && TutorialId == "H")
        {
            if (Globals.english) labels.Text = "SQUIRREL UNLOCKED\n\"DOUBLE JUMP\"\nJUMP TWICE!";
            else labels.Text = "ESQUILO OBTIDO\n\"SALTO DUPLO\"\nPULE DUAS VEZES!";
        }

        if (Globals.animal == 3 && TutorialId == "I")
        {
            if (Globals.english) labels.Text = "BIRD UNLOCKED\n\"HOVER FLY\"\nFALL SLOWLY!";
            else labels.Text = "PÁSSARO OBTIDO\n\"VOAR PAIRANDO\"\nCAIA LENTO!";
        }

        if (Globals.animal == 4 && TutorialId == "J")
        {
            if (Globals.english) labels.Text = "FROG UNLOCKED\n\"SUPER JUMP\"\nJUMP HIGH!";
            else labels.Text = "SAPO OBTIDO\n\"SUPER SALTO\"\nPULE ALTO!";
        }
    }

    private bool WasCompleted()
    {
        var tutorials = Globals.tutorials.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
        return tutorials.Contains(TutorialId);
    }

    private void RegisterAsCompleted()
    {
        var tutorials = Globals.tutorials.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

        if (!tutorials.Contains(TutorialId))
        {
            tutorials.Add(TutorialId);
            Globals.tutorials = string.Join(",", tutorials);
        }
    }
}

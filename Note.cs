using Godot;

public partial class Note : Area2D
{
    // === Configurations ===
    [Export] public int notevalue { get; set; } = 5;
    [Export] private PackedScene[] powerUps;

    // === States ===
    public bool collected = false, triedTransform = false;
    private int incrementIndex = 0;
    private static int lastPowerUpIndex = -1;
    private float offsetX;

    // === Nodes ===
    [Export] private AnimationPlayer anim;
    [Export] private AudioStreamPlayer notesfx, counterSfx;
    [Export] private CollisionShape2D collisionShape;
    [Export] private Timer incrementTimer;

    public override void _PhysicsProcess(double delta)
    {
        if (Globals.player == null)
        {
            Globals.player = GetTree().Root.FindChild("Player", true, false) as Node2D;
            if (Globals.player == null)
                GD.PrintErr("[Note] ⚠️ Player não encontrado na cena.");
        }

        offsetX = GlobalPosition.X - Globals.player.GlobalPosition.X;

        if (!triedTransform)
            TryTransformIntoPowerUp();
    }

    private void TryTransformIntoPowerUp()
    {
        if (Globals.player == null)
            return;

        if (offsetX > 1280 || offsetX < 640)
            return;

        if (Globals.pwactive)
        {
            return;
        }

        float roll = GD.Randf();
        if (roll <= 0.1)
        {
            triedTransform = true;
            TransformIntoPowerUp();
        }
        else
            triedTransform = true;
    }

    private void TransformIntoPowerUp()
    {
        if (powerUps == null || powerUps.Length == 0)
        {
            GD.PrintErr("[Note] ⚠️ Nenhum PowerUp definido!");
            return;
        }

        int index;
        do
        {
            index = (int)(GD.Randi() % (ulong)powerUps.Length);
        } while (index == lastPowerUpIndex && powerUps.Length > 1);

        lastPowerUpIndex = index;
        Globals.pwactive = true;

        Node2D instance = powerUps[index].Instantiate<Node2D>();
        GetParent().AddChild(instance);
        instance.Position = Position;

        QueueFree();
    }

    private void OnNoteEntered(Node node)
    {
        if (collected || (!node.IsInGroup("Player") && !node.IsInGroup("Collector")))
            return;

        collected = true;
        Globals.notehud = true;
        anim.Play("Collect");

        if (Globals.sound)
        {
            notesfx.Play();
            if (notevalue > 1)
                counterSfx.Play();
        }

        collisionShape.CallDeferred("queue_free");

        incrementIndex = 0;
        incrementTimer.Start();
    }

    private void OnAnimAnimationFinished(StringName animName)
    {
        if (animName == "Collect")
            QueueFree();
    }

    private void OnIncrementTimeout()
    {
        if (incrementIndex < notevalue)
        {
            Globals.note += 1;
            incrementIndex++;
        }
        else
        {
            incrementTimer.Stop();
            if (counterSfx.Playing)
                counterSfx.Stop();
        }
    }

    private async void EndAudio()
    {
        await ToSignal(notesfx, "finished");
    }

    // === Save / Load ===
    public Godot.Collections.Dictionary Save()
    {
        return new Godot.Collections.Dictionary
        {
            ["position"] = Position,
            ["rotation"] = Rotation,
            ["active"] = !collected
        };
    }

    public void Carregar(Godot.Collections.Dictionary data)
    {
        Position = (Vector2)data["position"];
        Rotation = (float)data["rotation"];
        collected = !(bool)data["active"];

        if (collected)
            QueueFree();
    }
}

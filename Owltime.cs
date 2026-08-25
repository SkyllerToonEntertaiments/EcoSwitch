using Godot;

public partial class Owltime : Area2D
{
    private bool collected = false;
    [Export] private CollisionShape2D collision;
    [Export] private AnimationPlayer animation;

    private async void OnBodyEntered(Node2D body)
    {
        if (collected || !body.IsInGroup("Player"))
            return;

        collected = true;
        collision.CallDeferred("queue_free");
        Globals.owltime = false;
        await ToSignal(GetTree().CreateTimer(0.05), "timeout");
        Globals.owltime = true;
        animation.Play("Collect");
        await ToSignal(animation, "animation_finished");   
        QueueFree();
    }
}
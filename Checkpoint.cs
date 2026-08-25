using Godot;

public partial class Checkpoint : Area2D
{
    private bool check = false;
    [Export] private AnimatedSprite2D anim;
    [Export] private AudioStreamPlayer bearSfx;

    private async void OnBodyEntered(Node2D body)
    {
        if (body.IsInGroup("Player") && !check)
        {
            check = true;

            if (Globals.sound)
                bearSfx.Play();

            anim.Play("Transition");

            await ToSignal(anim, AnimatedSprite2D.SignalName.AnimationFinished);

            anim.Play("On");
        }
    }
}


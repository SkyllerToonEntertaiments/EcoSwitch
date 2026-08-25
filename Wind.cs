using Godot;

public partial class Wind : Area2D
{
    [Export] private AudioStreamPlayer2D windSfx;
    [Export] private AudioStreamPlayer windsfx;
    [Export] private int control = 0;

    public override void _PhysicsProcess(double delta)
    {
        if (!Globals.sound)
        {
            windSfx.Stop();
        }
        else if (windSfx != null)
        {
            if (!windSfx.Playing)
                windSfx.Play();
        }
    }

    private void _on_body_entered(Node2D body)
    {
        if (body.IsInGroup("Player"))
        {
            if (Globals.sound && windsfx != null)
                windsfx.Play();
                
            if (control == 0)
                body.Set("wind", true);
            else
                body.Set("wind2", true);
        }
    }

    private void _on_body_exited(Node2D body)
    {
        if (body.IsInGroup("Player"))
        {
            if (control == 0)
            {
                body.Set("wind", false);
            }
            else
                body.Set("wind2", false);
        }
    }
}


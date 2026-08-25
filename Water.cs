using Godot;

public partial class Water : Area2D
{
    [Export] private AudioStreamPlayer2D waterSfx;
    [Export] private AudioStreamPlayer swin, splash;

    public override void _PhysicsProcess(double delta)
    {
        if (!Globals.sound)
        {
            waterSfx.Stop();
        }
        else if (!waterSfx.Playing)
        {
            waterSfx.Play();
        }

        if (swin.Playing && !Globals.sound)
        {
            swin.Stop();
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (!body.IsInGroup("Player"))
            return;

        if (Globals.sound)
        {
            splash.Play();
            swin.Play();
        }

        body.Set("water", true);
    }

    private void OnBodyExited(Node2D body)
    {
        if (!body.IsInGroup("Player"))
            return;

        if (Globals.sound && IsInsideTree())
        {
            splash.Play();
        }
        if (swin.Playing)
            swin.Stop();
        body.Set("water", false);
    }
}

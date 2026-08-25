using Godot;

public partial class Hand : HBoxContainer
{
    [Export] private int control = 0;

    public override void _PhysicsProcess(double delta)
    {
        if (Globals.begins == 10) QueueFree();
            
        if (Globals.begins != control) Visible = false;
        else if (Globals.begins == control) Visible = true;
    }
}

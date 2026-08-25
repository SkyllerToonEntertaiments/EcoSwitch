using Godot;

public partial class Arrow : CharacterBody2D
{
    [Export] public float speed = -320f;
    [Export] Timer timer;
    [Export] AudioStreamPlayer2D arrowsfx;

    public override void _Ready()
    {
        timer.Start();
    }
    public override void _PhysicsProcess(double delta)
    {
        Velocity = new Vector2(speed, Velocity.Y);
        MoveAndSlide();
    }

    private void OnTimerTimeout()
    {
        QueueFree();
    }  
}

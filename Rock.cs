using Godot;

public partial class Rock : CharacterBody2D
{
    [Export] public float gravity = 900f, jump = -300f, speed = -100f;
    private bool spin, time;
    [Export] Timer timer;
    [Export] AudioStreamPlayer2D rocksfx;
    [Export] AnimationPlayer anim;

    public override void _PhysicsProcess(double delta)
    {
        if (time)
        {
            time = false;
            timer.Start();
            spin = true;
        }

        if (spin)
        {
            if (!IsOnFloor())
                Velocity += new Vector2(0, gravity * (float)delta);

            Velocity = new Vector2(speed, Velocity.Y);

            if (IsOnFloor())
            {
                if (Globals.sound)
                    rocksfx.Play();

                Velocity = new Vector2(speed, jump);
            }

            MoveAndSlide();
        }
    }

    private void OnDetectboxEntered(Node body)
    {
        if (body.IsInGroup("Player") && !spin)
        {
            time = true;
        }
    }

    private void OnDamageboxEntered(Node body)
    {
        if (body.IsInGroup("Player"))
        {
            SetCollisionMaskValue(1, false);
            SetCollisionMaskValue(6, false);
        }
    }

    private void OnTimerTimeout()
    {
        if (rocksfx.Playing)
            rocksfx.Stop();
        QueueFree();
    }  
}

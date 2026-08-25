using Godot;
using System.Linq;

public partial class PlayerSquirrel : CharacterBody2D
{
    // === Statistics ===
    private const float GRAVITY = 720f, SPEED = 120f, JUMP = -280f;
    private float speed = SPEED, jump = JUMP, beginstime = 1f;
    private bool jumpfloor = false, jumpair = false;

    // === States ===
    private string state = "Squirrel";
    private bool jumping = false, fall = false, hurted = false, wind = false, wind2 = false;
    private bool lockplayer = false, exit = false, begins = false;

    // === Nodes ===
    [Export] private Sprite2D sprite;
    [Export] private Area2D hurtbox;
    [Export] private Timer exittimer;
    [Export] private AudioStreamPlayer jumpsfx, runsfx, hurtsfx;
    [Export] private AnimationPlayer animation;

    public override void _Ready()
    {
        if (Globals.switcher)
        {
            begins = true;
            Globals.switcher = false;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (beginstime > 0 && begins)
        {
            beginstime -= (float)delta;
        }
        
        if (beginstime <= 0)
            begins = false;

        if (exit)
            speed = -240;
        else if (Velocity.X < 120)
            Velocity += new Vector2(0, -20);

        if (Globals.exit || (Globals.animal != 2 && !exit))
        {
            exit = true;
            exittimer.Start();
            Globals.exit = false;
        }

        if (Globals.lockFlag)
            lockplayer = true;
        else
            lockplayer = false;
        
        Velocity = new Vector2(speed, Velocity.Y);

        ApplyGravity(delta);
        SetState();
        WindState();
        JumpState();
        UpdateColor();
        MoveAndSlide();
    }

    private void ApplyGravity(double delta)
    {
        if (!IsOnFloor())
        {
            Velocity += new Vector2(0, GRAVITY * (float)delta);

            if (Velocity.Y > 0)
            {
                fall = true;
                jumping = false;
            }
            else if (Velocity.Y < 0)
            {
                jumping = true;
                fall = false;
            }
        }
        else
        {
            fall = false;
            jumping = false;
            jumpfloor = false;
            jumpair = false;
        }
    }

    private void UpdateColor()
    {
        if (hurted)
        {
            sprite.Modulate = new Color(1, 0, 0, 1);
        }
        else if (Globals.totem || begins)
        {
            sprite.Modulate = new Color(1, 1, 0, 1);
        }
        else
            sprite.Modulate = new Color(1, 1, 1, 1);
    }

    private void SetSound()
    {
        if (!Globals.sound)
        {
            SoundOff();
            return;
        }
    
        if (!runsfx.Playing)
            runsfx.Play();
    }

    private void SoundOff()
    {
        if (runsfx.Playing)
            runsfx.Stop();
        if (jumpsfx.Playing)
            jumpsfx.Stop();
    }

    private void SetState()
    {
        if (IsOnFloor() && Velocity.X == 0)
        {
            SoundOff();
            state = "Squirrel";
        }
        else if (IsOnFloor() && Velocity.X != 0 && !lockplayer)
        {
            SetSound();
            state = "Squirrel_run";
        }
        else if (!IsOnFloor())
        {
            SoundOff();
            state = "Squirrel_run";
        }
        else if (fall)
        {
            state = "Squirrel_jump2";
        }
        else if (jumping)
        {
            SoundOff();
            state = "Squirrel_jump";
        }

        if (animation.CurrentAnimation != state)
            animation.Play(state);
    }

    private void JumpState()
    {
        if (Input.IsActionJustPressed("touch") && !lockplayer && !Globals.Sswitch && !exit)
        {
            if (Globals.begins < 3)
                Globals.begins = 3;

            if (Globals.sound)
                jumpsfx.Play();

            jumping = true;

            if (!jumpfloor && IsOnFloor())
            {
                Velocity = new Vector2(Velocity.X, jump);
                jumpfloor = true;
            }
            if (!jumpair && !IsOnFloor())
            {
                Velocity = new Vector2(Velocity.X, jump);
                jumpair = true;
            }
            
        }

        if (Input.IsActionJustReleased("touch") && Velocity.Y < 0)
        {
            jumping = false;
            fall = true;
        }
    }

    private void On_ExitTimer_Timeout()
    {
        Globals.released = false;
        QueueFree();
    }

    private void OnHurtboxEntered(Node node)
    {
        if (exit || begins || Globals.totem || lockplayer || !node.IsInGroup("Enemies") || Globals.animal != 2)
        {
            return;
        }

        Globals.animalslife[1] = 0;

        if (Globals.sound)
            hurtsfx.Play();

        hurted = true;
        Globals.switcher = true;
        
        int current = Globals.animal;
        int[] aliveTeam = Globals.team
            .Where(a => a != 0 && a != current && Globals.animalslife[a - 1] == 1).ToArray();

        if (aliveTeam.Length > 0)
        {
            Globals.animal = aliveTeam[GD.Randi() % aliveTeam.Length];
            Globals.transform = true;
        }
        else
        {
            Globals.life--;

            if (Globals.life < 0)
            {
                hurtbox.SetCollisionMaskValue(3, false);
                Globals.lockFlag = true;
                Globals.control = false;
                Globals.exit = true;
            }
        }  
    }

    private void WindState()
    {
        if (wind && !lockplayer)
        {
            Vector2 targetPos = Position + new Vector2(speed * 0.8f, jump * 0.4f);
            var tween = CreateTween();
            tween.SetTrans(Tween.TransitionType.Sine);
            tween.SetEase(Tween.EaseType.Out);
            tween.TweenProperty(this, "position", targetPos, 0.5);
        }

        if (wind2)
        {
            Vector2 targetPos = Position + new Vector2(speed, 0);
            var tween = CreateTween();
            tween.SetTrans(Tween.TransitionType.Sine);
            tween.SetEase(Tween.EaseType.Out);
            tween.TweenProperty(this, "position", targetPos, 0.5);
        }
    }
}

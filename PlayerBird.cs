using Godot;
using System.Linq;

public partial class PlayerBird : CharacterBody2D
{
    // === Statistics ===
    private const float GRAVITY = 720f, MAX_FLY_TIME = 0.8f, SPEED = 120f, FLY = -160f;
    private float speed = SPEED, fly = FLY, flyTime = 0f, beginstime = 1f;

    // === States ===
    private string state = "Bird";
    private bool flying = false, fall = false, hurted = false, wind = false, wind2 = false;
    private bool lockplayer = false, exit = false, begins = false;

    // === Nodes ===
    [Export] private Sprite2D sprite;
    [Export] private Area2D hurtbox;
    [Export] private Timer exittimer;
    [Export] private AudioStreamPlayer flysfx, hurtsfx;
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
        {
            speed = -240;
        }
        else if (Velocity.X < 120)
            Velocity += new Vector2(0, -20);

        if (Globals.exit || (Globals.animal != 3 && !exit))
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
        FlyState(delta);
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
                flying = false;
            }
        }
        else
        {
            fall = false;
            flying = false;
            flyTime = 0;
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
    
        if (!flysfx.Playing)
            flysfx.Play();
    }

    private void SoundOff()
    {
        if (flysfx.Playing)
            flysfx.Stop();
    }

    private void SetState()
    {
        if (IsOnFloor() && Velocity.X == 0)
        {
            SoundOff();
            state = "Bird";
        }
        else if (IsOnFloor() && Velocity.X != 0 && !lockplayer)
        {
            SetSound();
            state = "Bird_fly";
        }
        else if (!IsOnFloor())
        {
            SoundOff();
            state = "Bird_fly";
        }
        else if (fall)
        {
            state = "Bird_fly";
        }
        else if (flying)
        {
            SoundOff();
            state = "Bird_fly";
        }

        if (animation.CurrentAnimation != state)
            animation.Play(state);
    }

    private void FlyState(double delta)
    {
        if (lockplayer || Globals.Sswitch || exit)
            return;

        if (Input.IsActionJustReleased("touch"))
        {
            fall = true;
            flying = false;
        }    

        if (Input.IsActionJustPressed("touch") && !fall)
        {
            if (Globals.begins < 3)
                Globals.begins = 3;

            flying = true;
            flyTime = 0f;
            if (Globals.sound)
                flysfx.Play();
        }

        if (Input.IsActionPressed("touch") && flying && !fall)
        {
            flyTime += (float)delta;

            if (flyTime < MAX_FLY_TIME)
            {
                Velocity = new Vector2(Velocity.X, fly);
            }
            else
            {
                flying = false;
                fall = true;
            }
        }
        
        if (Input.IsActionPressed("touch") && fall)
        {
            if (Velocity.Y > 100f)
                Velocity = new Vector2(Velocity.X, 20f);
        }
    }

    private void On_ExitTimer_Timeout()
    {
        Globals.released = false;
        QueueFree();
    }

    private void OnHurtboxEntered(Node node)
    {
        if (exit || begins || Globals.totem || lockplayer || !node.IsInGroup("Enemies") || Globals.animal != 3)
        {
            return;
        }

        Globals.animalslife[2] = 0;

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
            Vector2 targetPos = Position + new Vector2(speed * 0.8f, fly * 0.4f);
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
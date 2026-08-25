using Godot;

public partial class Enemie : CharacterBody2D
{
    // === States ===
    private int direction = -1;
    private bool dead = false, poof = false;

    // === Nodes ===
    [Export] private CollisionShape2D collision, collision2, collision3;
    [Export] private Sprite2D sprite;
    [Export] private AnimationPlayer anim;
    [Export] private AudioStreamPlayer hurtSfx;
    [Export] private AudioStreamPlayer2D walkSfx;

    public override void _PhysicsProcess(double delta)
    {
        if (poof)
        {
            sprite.Position += new Vector2(-60, -60) * (float)delta; 
        }

        HandleSound();
    }

    private void HandleSound()
    {
        if (!Globals.sound)
        {
            walkSfx.Stop();
        }
        else if (!walkSfx.Playing)
        {
            walkSfx.Play();
        }
    }

    private void _OnAnimAnimationStarted(StringName animName)
    {
        if (animName == "Poof")
        {
            poof = true;
        }
        if (animName == "IBee-hurt")
            {
                Die();
            }
    }

    private void _OnAnimAnimationFinished(StringName animName)
    {
        if (animName == "IBee-hurt")
        {
            hurtSfx.Stop();
            QueueFree();
        }
    }

    private void Die()
    {
        PlayHurt();
        DisableEnemy();
    }

    private void PlayHurt()
    {
        if (Globals.sound && hurtSfx != null)
            hurtSfx.Play();
    }

    private void DisableEnemy()
    {
        direction = 0;
        dead = true;

        foreach (var col in new[] { collision, collision2, collision3 })
        {
            if (col != null)
                col.QueueFree();
        }
    }
}


using Godot;
using System.Linq;

public partial class Switcher : Area2D
{
    private bool collected = false;
    [Export] private CollisionShape2D collision;
    [Export] private AnimationPlayer animation;
    [Export] private AudioStreamPlayer2D buzzsfx;
    [Export] private AudioStreamPlayer poofsfx;
    [Export] private float speed = 160f;
    private CharacterBody2D target = null;

    public override void _Process(double delta)
    {
        if (!Globals.sound && buzzsfx != null)
        {
            if (buzzsfx.Playing)
                buzzsfx.Stop();
        }
        else if (buzzsfx != null)
        {
            if (!buzzsfx.Playing)
                buzzsfx.Play();
        }

        if (target == null || !GodotObject.IsInstanceValid(target) || !target.IsInsideTree())
        {
            target = GetTree().GetNodesInGroup("Player").FirstOrDefault() as CharacterBody2D;
            return;
        }
        
        if (Globals.released)
        {
            if (Globals.sound && poofsfx != null)
                poofsfx.Play();

            collected = true;
            speed = 0;

            if (GodotObject.IsInstanceValid(collision))
                collision.CallDeferred("queue_free");

            animation.Play("Collect");
        }
        

        Vector2 direction = (target.GlobalPosition - GlobalPosition).Normalized();
        GlobalPosition += direction * speed * (float)delta;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (collected || !body.IsInGroup("Player"))
            return;

        if (Globals.sound && poofsfx != null)
                poofsfx.Play();

        collected = true;
        speed = 0;
        collision.CallDeferred("queue_free");

        int currentAnimal = Globals.animal;
        int[] aliveTeam = Globals.team
            .Where(a => a != 0 && a != currentAnimal && Globals.animalslife[a - 1] == 1).ToArray();

        if (aliveTeam.Length > 0)
        {
            int newAnimal = aliveTeam[GD.Randi() % aliveTeam.Length];
            Globals.animal = newAnimal;
            Globals.transform = true;
        }
        
        animation.Play("Collect");
    }
    
    private void _OnAnimAnimationFinished(StringName animName)
    {
        if (animName == "Collect")
        {
            QueueFree();
        }
    }
}
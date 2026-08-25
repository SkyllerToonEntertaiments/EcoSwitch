using Godot;

public partial class Hitbox : Area2D
{
    private void OnBodyEntered(Node2D body)
    {
        if (body is PlayerDeer deer)
        {
            deer.Velocity = new Vector2(deer.Velocity.X, deer.jump);

            GetNode<Node2D>("../Sprite2").Visible = true;
            GetNode<AnimationPlayer>("../Anim2").Play("Poof");
            GetNode<AnimationPlayer>("../Anim").Play("IBee-hurt");
        }
    }
}


using Godot;

public partial class Dragonfly : Area2D
{
    [Export] private float speed = 240f, searchRadius = 400f, followLerp = 0.03f, minDistanceToNote = 5f;
    [Export] private float minDistanceToPlayer = 40f, minOffsetAhead = 24f;
    [Export] private AnimationPlayer animation;
    private bool active = false, deactivating = false;
    private Node2D player;

    public override void _Process(double delta)
    {
        if (player == null)
        {
            player = Globals.player;
        }

        if (!active)
            return;

        if (Globals.forget)
            return;

        if (!Globals.dragonfly)
        {
            Deactivate();
            return;
        }

        FollowTarget(delta);
        KeepAheadOfPlayer();
    }

    private void FollowTarget(double delta)
    {
        Node2D target = FindClosestNote() ?? player;
        if (target == null)
            return;

        float distance = GlobalPosition.DistanceTo(target.GlobalPosition);

        if (target is Note note && !note.collected && distance > minDistanceToNote)
        {
            Vector2 dir = (target.GlobalPosition - GlobalPosition).Normalized();
            GlobalPosition += dir * speed * (float)delta;
        }
        else if (target == player && distance > minDistanceToPlayer)
        {
            GlobalPosition = GlobalPosition.Lerp(target.GlobalPosition, followLerp);
        }
    }

    private Node2D FindClosestNote()
    {
        Node2D closest = null;
        float minDist = float.MaxValue;

        foreach (Node node in GetTree().GetNodesInGroup("Notes"))
        {
            if (node is Note note && !note.collected)
            {
                float dist = GlobalPosition.DistanceTo(note.GlobalPosition);
                if (dist < minDist && dist <= searchRadius)
                {
                    minDist = dist;
                    closest = note;
                }
            }
        }

        return closest;
    }

    private void KeepAheadOfPlayer()
    {
        if (player == null)
            return;

        float desiredX = player.GlobalPosition.X + minOffsetAhead;
        float distanceBehind = desiredX - GlobalPosition.X;

        if (distanceBehind > 0)
        {
            if (distanceBehind < 50f)
            {
                GlobalPosition = GlobalPosition.Lerp(
                    new Vector2(desiredX, GlobalPosition.Y),
                    0.1f
                );
            }
            else
            {
                Vector2 dir = (new Vector2(desiredX, player.GlobalPosition.Y) - GlobalPosition).Normalized();
                GlobalPosition += dir * speed * 2f * (float)GetProcessDeltaTime();
            }
        }
    }

    private async void OnBodyEntered(Node2D body)
    {
        if (!body.IsInGroup("Player") || active)
            return;

        Globals.dragonfly = false;
        await ToSignal(GetTree().CreateTimer(0.1), "timeout");
        Globals.dragonfly = true;

        active = true;
        
        var globalpos = GlobalPosition;
        GetParent()?.RemoveChild(this);
        player.AddChild(this);
        GlobalPosition = globalpos;
    }

    public async void Deactivate()
    {
        if (deactivating || !IsInstanceValid(this))
            return;
            
        deactivating = true;

        if (!IsInsideTree())
            return;

        animation.Play("Exit");
        await ToSignal(animation, "animation_finished");
        QueueFree();
    }
}
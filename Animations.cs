using Godot;

public partial class Animations : AnimationPlayer
{
    public static Animations Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
    }

    public void AnimPlay(string anim)
    {
        Play(anim);
    }
}

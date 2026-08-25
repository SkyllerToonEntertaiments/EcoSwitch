using Godot;

public partial class Player : Node2D
{
	private bool transforming = false, arrow = false, shoot = false, release = false, begins = false;
	public Vector2 posit = new Vector2(80, 282);
	[Export] public PackedScene Deer, Squirrel, Bird, Frog;
	[Export] public Sprite2D sight; [Export] AnimationPlayer sight_anim;
	[Export] public Camera2D Camera;
	[Export] private AudioStreamPlayer totemsfx, bowreleasesfx, bowloadsfx;
	[Export] public PackedScene SceneToSpawn;
	[Export] public PackedScene SwitcherScene;
	public static Player Instance { get; private set; }
    private Timer timer;
	public CharacterBody2D currentAnimal;
	private Node2D currentProjectile;

	public override void _Ready()
	{
		Instance = this;
		Globals.player = this;
		Globals.released = false;

		if (timer == null)
		{
			timer = new Timer();
			AddChild(timer);
			timer.Timeout += OnTimerTimeout;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (Globals.animal == 0) return;

		if (Globals.game)
		{
			if (currentAnimal == null && !begins)
			{
				Sswitch();
				Globals.released = false;
				begins = true;
				return;
			}
		}

		sight.Visible = Globals.game;

		if (!Globals.sound && bowloadsfx.Playing)
			bowloadsfx.Stop();

		if (shoot)
		{
			shoot = false;
			release = true;
			sight_anim.Play("Shoot");
			if (Globals.sound && bowreleasesfx != null)
				bowreleasesfx.Play();
		}

		if (Globals.sound && totemsfx != null)
		{
			if ((Globals.totem || Globals.scorex2) && !totemsfx.Playing)
				totemsfx.Play();
			else if (!Globals.totem && !Globals.scorex2 && totemsfx.Playing)
				totemsfx.Stop();
		}

		if (currentAnimal != null && !Globals.forget)
		{
			if (!transforming)
				GlobalPosition = new Vector2(posit.X, 260);
			else
				GlobalPosition = new Vector2(GlobalPosition.X, 260);

			if (!Globals.revive && currentAnimal != null)
			{
				posit = currentAnimal.GlobalPosition;

				if (!release)
				{
					sight.GlobalPosition = sight.GlobalPosition.Lerp(
						new Vector2(sight.GlobalPosition.X, posit.Y - 70), 0.05f);
				}
				else if (GodotObject.IsInstanceValid(currentProjectile))
				{
					sight.GlobalPosition = sight.GlobalPosition.Lerp(
						new Vector2(sight.GlobalPosition.X, currentProjectile.GlobalPosition.Y - 70), 0.05f);
				}
			}
			else
			{
				posit = GlobalPosition;
			}
		}

		if (Globals.transform)
		{
			Globals.transform = false;
			transforming = true;
			Sswitch();
		}

		if (Globals.team[1] == 0 && Globals.team[2] == 0 && Globals.revive)
		{
			Globals.transform = false;
			transforming = true;
			Sswitch();
		}

		if (!arrow && Globals.game)
		{
			SetRandomWaitTime();
			arrow = true;
		}
	}

	private void SpawnAnimal(PackedScene animalScene)
	{
		if (currentAnimal != null && !Globals.revive)
		{
			Globals.exit = true;
			Globals.released = true;
		}

		currentAnimal = animalScene.Instantiate<CharacterBody2D>();
		currentAnimal.GlobalPosition = posit + new Vector2(0, -20);
		GetParent().CallDeferred("add_child", currentAnimal);

		if (Camera != null)
		{
			var camTween = Camera.CreateTween();
			camTween.TweenProperty(Camera, "zoom", new Vector2(1.2f, 1.2f), 0.15)
				.SetEase(Tween.EaseType.Out);
			camTween.TweenProperty(Camera, "zoom", new Vector2(1f, 1f), 0.25)
				.SetEase(Tween.EaseType.In)
				.SetDelay(0.1);
		}

		currentAnimal.Modulate = new Color(1, 1, 1, 0);
		var tween = currentAnimal.CreateTween();
		tween.TweenProperty(currentAnimal, "modulate:a", 1f, 0.2)
			.SetEase(Tween.EaseType.Out);

		transforming = false;
		Globals.revive = false;
		Globals.lockFlag = false;
	}

	public void Sswitch()
	{
		switch (Globals.animal)
		{
			case 1:
				if (Globals.animalslife[0] == 1) SpawnAnimal(Deer); break;
			case 2:
				if (Globals.animalslife[1] == 1) SpawnAnimal(Squirrel); break;
			case 3:
				if (Globals.animalslife[2] == 1) SpawnAnimal(Bird); break;
			case 4:
				if (Globals.animalslife[3] == 1) SpawnAnimal(Frog); break;
		}
	}

	private void SetRandomWaitTime()
	{
		float randomTime = (float)GD.RandRange(1.0, 10.0);
    	timer.WaitTime = randomTime;
		timer.Start();
		if (Globals.sound && (bowloadsfx == null || !bowloadsfx.Playing))
			bowloadsfx.Play();
	}

	private void OnTimerTimeout()
	{
		if (Globals.forget)
			return;

		if (SceneToSpawn == null || SwitcherScene == null)
			return;

		float chance = (float)GD.RandRange(0.0, 1.0);
		Node2D instance;

		if (chance < 0.8f)
		{
			shoot = true;
			instance = SceneToSpawn.Instantiate<Node2D>();
		}
		else
			instance = SwitcherScene.Instantiate<Node2D>();

		if (bowloadsfx != null && bowloadsfx.Playing)
			bowloadsfx.Stop();

		AddChild(instance);
		instance.GlobalPosition = new Vector2(posit.X + 640, posit.Y);

		currentProjectile = instance;

		SetRandomWaitTime();
	}
	
	private void _OnAnimAnimationFinished(StringName animName)
    {
        if (animName == "Shoot")
        {
			sight_anim.Play("Default");
			release = false;
			currentProjectile = null;
        }
    }
}

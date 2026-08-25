using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class GroundSpawner : Node
{
    [Export] public PackedScene StartScene { get; set; }
    [Export] public Godot.Collections.Array<PackedScene> Difficulty0 { get; set; } = new();
    [Export] public Godot.Collections.Array<PackedScene> Difficulty1 { get; set; } = new();
    [Export] public Godot.Collections.Array<PackedScene> Difficulty2 { get; set; } = new();
    [Export] public Godot.Collections.Array<PackedScene> Difficulty3 { get; set; } = new();
    [Export] public Godot.Collections.Array<PackedScene> Difficulty4 { get; set; } = new();
    [Export] public BackgroundManager BackgroundManager { get; set; }
    [Export] public int PoolSize = 8;
    [Export] public float SegmentLength = 16f;
    [Export] private Node2D Player;
    private bool _usedStartScene = false;
    private List<Node2D> _segments = new();
    private int _orderIndex = 0, _lastDifficulty = 0;
    private List<PackedScene> _currentScenes = new();
    private Random _rng = new Random();
    private int _lastDifficulty4SceneCount = 0;

    public override void _Ready()
    {
        _lastDifficulty = Globals.difficulty;

        UpdateCurrentScenes();

        if (_currentScenes.Count == 0)
        {
            GD.PrintErr("Nenhuma cena configurada para a dificuldade atual!");
            return;
        }

        for (int i = 0; i < PoolSize; i++)
        {
            Node2D ground;

            if (!_usedStartScene && StartScene != null)
            {
                ground = StartScene.Instantiate<Node2D>();
                _usedStartScene = true;
            }
            else
            {
                ground = InstantiateNextScene();
            }

            ground.Position = new Vector2(i * SegmentLength, 0);
            AddChild(ground);
            _segments.Add(ground);
        }
    }

    public override void _Process(double delta)
    {
        if (Player == null || _currentScenes.Count == 0)
            return;

        if (NeedUpdateScenes())
            UpdateCurrentScenes();

        var first = _segments[0];
        if (Player.GlobalPosition.X - first.GlobalPosition.X > SegmentLength * 3)
        {
            _segments.RemoveAt(0);
            first.QueueFree();

            var newGround = InstantiateNextScene();
            newGround.Position = new Vector2(_segments[^1].Position.X + SegmentLength, 0);
            AddChild(newGround);
            _segments.Add(newGround);
        }
    }

    private Node2D InstantiateNextScene()
    {
        if (_orderIndex >= _currentScenes.Count)
        {
            if (Globals.difficulty < 4)
            {
                Globals.difficulty++;
                Globals.scorecount = Globals.scorecount * 2;
                Globals.scorex2count = Globals.scorex2count * 2;
                UpdateCurrentScenes();
            }
            else
            {
                _orderIndex = 0;
                Shuffle(_currentScenes);
            }
        }

        var scene = _currentScenes[_orderIndex];
        _orderIndex++;

        if (Globals.difficulty >= 4)
        {
            _lastDifficulty4SceneCount++;

            if (_lastDifficulty4SceneCount >= 10)
            {
                _lastDifficulty4SceneCount = 0;
                BackgroundManager?.TriggerNextBackground();
            }
        }

        return scene.Instantiate<Node2D>();
    }

    private void UpdateCurrentScenes()
    {
        _currentScenes.Clear();

        Godot.Collections.Array<PackedScene> source = Globals.difficulty switch
        {
            0 => Difficulty0,
            1 => Difficulty1,
            2 => Difficulty2,
            3 => Difficulty3,
            4 => Difficulty4,
            _ => new Godot.Collections.Array<PackedScene>()
        };

        if (Globals.difficulty > 0)
            BackgroundManager?.TriggerNextBackground();

        if (source.Count == 0)
        {
            GD.PrintErr($"Nenhuma cena configurada para dificuldade {Globals.difficulty}");
            return;
        }

        List<PackedScene> allScenes = new(source);

        if (Globals.difficulty >= 4)
        {
            _currentScenes = allScenes;
        }
        else
        {
            int takeCount = Math.Min(10, allScenes.Count);
            Shuffle(allScenes);
            _currentScenes = allScenes.Take(takeCount).ToList();
        }

        _orderIndex = 0;
    }

    private void Shuffle<T>(List<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = _rng.Next(n + 1);
            (list[k], list[n]) = (list[n], list[k]);
        }
    }

    private bool NeedUpdateScenes()
    {
        if (_lastDifficulty != Globals.difficulty)
        {
            _lastDifficulty = Globals.difficulty;
            return true;
        }
        return false;
    }
}

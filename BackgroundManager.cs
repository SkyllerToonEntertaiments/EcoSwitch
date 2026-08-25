using Godot;
using System;
using System.Collections.Generic;

public partial class BackgroundManager : Node2D
{
    // === Exporta conjuntos de backgrounds por dificuldade ===
    [Export] public Godot.Collections.Array<PackedScene> Difficulty0Backgrounds { get; set; } = new();
    [Export] public Godot.Collections.Array<PackedScene> Difficulty1Backgrounds { get; set; } = new();
    [Export] public Godot.Collections.Array<PackedScene> Difficulty2Backgrounds { get; set; } = new();
    [Export] public Godot.Collections.Array<PackedScene> Difficulty3Backgrounds { get; set; } = new();
    [Export] public Godot.Collections.Array<PackedScene> Difficulty4Backgrounds { get; set; } = new();
    [Export] public float TransitionDuration { get; set; } = 1.0f;
    private ParallaxBackground _current;
    private ParallaxBackground _next;
    private float _timer = 0f;
    private bool _isTransitioning = false;
    private Random _rng = new Random();
    private List<PackedScene> _difficulty4Pool = new();
    private int _difficulty4Index = 0;

    public override void _Ready()
    {
        // Inicializa com o background da dificuldade atual
        PackedScene firstScene = GetRandomBackgroundForDifficulty(Globals.difficulty);
        if (firstScene == null)
        {
            GD.PrintErr("Nenhum background configurado para dificuldade atual!");
            return;
        }

        _current = firstScene.Instantiate<ParallaxBackground>();
        AddChild(_current);
    }

    public override void _Process(double delta)
    {
        if (!_isTransitioning)
            return;

        _timer += (float)delta;
        float t = Mathf.Clamp(_timer / TransitionDuration, 0f, 1f);

        if (_next == null || _current == null)
            return;

        // sincroniza offset do próximo para não "pular"
        _next.ScrollOffset = _current.ScrollOffset;

        // crossfade
        SetBackgroundAlpha(_next, t);
        SetBackgroundAlpha(_current, 1f - t);

        if (t >= 1f)
        {
            // terminou a transição
            _current.QueueFree();
            _current = _next;
            _next = null;
            _isTransitioning = false;
        }
    }

    public void TriggerNextBackground()
    {
        if (_isTransitioning)
            return;

        // Escolhe novo background aleatório da dificuldade atual
        PackedScene nextScene = GetRandomBackgroundForDifficulty(Globals.difficulty);
        if (nextScene == null)
        {
            GD.PrintErr($"Nenhum background encontrado para dificuldade {Globals.difficulty}");
            return;
        }

        _next = nextScene.Instantiate<ParallaxBackground>();
        AddChild(_next);
        _next.Visible = true;
        SetBackgroundAlpha(_next, 0f);

        _timer = 0f;
        _isTransitioning = true;
    }

    private PackedScene GetRandomBackgroundForDifficulty(int difficulty)
    {
        Godot.Collections.Array<PackedScene> list = difficulty switch
        {
            0 => Difficulty0Backgrounds,
            1 => Difficulty1Backgrounds,
            2 => Difficulty2Backgrounds,
            3 => Difficulty3Backgrounds,
            4 => Difficulty4Backgrounds,
            _ => new Godot.Collections.Array<PackedScene>()
        };

        if (list.Count == 0)
            return null;

        if (difficulty < 4)
        {
            return list[_rng.Next(list.Count)];
        }

        if (_difficulty4Pool.Count == 0)
        {
            // cria nova rodada com todos os arquivos
            _difficulty4Pool = new List<PackedScene>(list);

            // embaralha
            int n = _difficulty4Pool.Count;
            while (n > 1)
            {
                n--;
                int k = _rng.Next(n + 1);
                ( _difficulty4Pool[k], _difficulty4Pool[n] ) = ( _difficulty4Pool[n], _difficulty4Pool[k] );
            }

            _difficulty4Index = 0;
        }

        // pega o próximo da lista embaralhada
        var selected = _difficulty4Pool[_difficulty4Index];
        _difficulty4Index++;

        // se chegou no fim → limpa pra iniciar próxima rodada
        if (_difficulty4Index >= _difficulty4Pool.Count)
        {
            _difficulty4Pool.Clear();
        }

        return selected;
    }

    private void SetBackgroundAlpha(ParallaxBackground bg, float alpha)
    {
        foreach (Node layerNode in bg.GetChildren())
        {
            if (layerNode is ParallaxLayer layer)
            {
                foreach (Node child in layer.GetChildren())
                {
                    if (child is CanvasItem ci)
                    {
                        Color c = ci.Modulate;
                        ci.Modulate = new Color(c.R, c.G, c.B, alpha);
                    }
                }
            }
        }
    }
}

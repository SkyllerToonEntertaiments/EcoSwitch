using Godot;

public partial class Globals : Node
{
    // === States ===
    public static int note = 0, score = 0, scorecount = 1, scorex2count = 2, life = 0, flyes = 0;
    public static int animal = 0, difficulty = 0, unlock = 0, begins = 0;
    public static int highScore = 0, totalNotes = 0, highNotes = 0;
    public static int totemLevel = 1, scorex2Level = 1, dragonflyLevel = 1, owltimelevel = 1;
    public static double pwcooldown = 20;
    public static string nickname = "", achievements = "", tutorials = "", language = "EN";

    // === Control Flags ===
    public static bool pwactive = false, transform = false, lockFlag = false, exit = false, released = false;
    public static bool game = false, pause = false, Sswitch = false, sound = true, options = false, control = true;
    public static bool notehud = false, lifehud = false, deer = false, squirrel = false, bird = false, frog = false;
    public static bool forget = false, revive = false, totem = false, scorex2 = false, dragonfly = false;
    public static bool english = false, switcher = false, gameover = false, owltime = false;

    // === Player Data ===
    public static Node2D player = null;
    public static int[] team = { 0, 0, 0 }, animalslife = { 1, 1, 1, 1 };
    
    public override void _Process(double delta)
    {
        if (!pwactive)
            pwcooldown = 10;

        if (pwactive && pwcooldown > 0 && game && !pause && !forget)
            pwcooldown -= delta;
        

        if (pwactive && pwcooldown <= 0)
        {
            pwactive = false;
            pwcooldown = 10;
        }
        
        if (life >= 0 || forget)
            gameover = false;
        else
            gameover = true;
    }
}
using Godot;
using System.Collections.Generic;

public partial class LanguageManager : Node
{
    public static LanguageManager Instance { get; private set; }
    private Dictionary<string, string> _currentDict = new();

    public override void _Ready()
    {
        Instance = this;
        LoadLanguage(Globals.language);
    }

    public void LoadLanguage(string code)
    {
        string path = $"res://lang_{code.ToLower()}.json";

        var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
        var json = Json.ParseString(file.GetAsText());

        _currentDict = json.AsGodotDictionary()
                           .ToStringDictionary();

        Globals.language = code;
    }

    public string T(string key)
    {
        if (_currentDict.TryGetValue(key, out string value))
            return value;

        return $"#{key}";
    }
}

public static class DictExt
{
    public static Dictionary<string, string> ToStringDictionary(this Godot.Collections.Dictionary dict)
    {
        var result = new Dictionary<string, string>();

        foreach (var key in dict.Keys)
            result[key.ToString()] = dict[key].ToString();

        return result;
    }
}

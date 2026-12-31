using System.Globalization;
using Brutal.ImGuiApi;
using Brutal.Numerics;
using HarmonyLib;
using KSA;
using StarMap.API;

namespace Autosave;

// Saves the game every few minutes while flying, into a few saves that take turns: autosave-1, autosave-2, ...
[StarMapMod]
public partial class Mod
{
    private static bool _on = true;
    private static int _minutes = 5;
    private static int _keep = 3;

    private static bool _open;
    private static double _flown;      // seconds of real time since the last autosave, not counting pauses and the editor
    private static bool _ready;

    private static string SettingsFile => Path.Combine(KSA.Constants.DocumentsFolderPath, "Autosave.settings.txt");

    [StarMapAllModsLoaded]
    public void OnFullyLoaded()
    {
        try
        {
            LoadSettings();
            var harmony = new Harmony("autosave.patches");
            harmony.Patch(Method(typeof(InputEvents), "ApplyInputEvents"), postfix: Hook(nameof(EveryFrame)));
            harmony.Patch(Method(typeof(Program), "OnGameLoaded"), postfix: Hook(nameof(AfterGameLoaded)));
            _ready = true;
            Log("ready");
        }
        catch (Exception e) { Log($"could not start, the game may have changed: {e.Message}"); }
    }

    private static void MenuClicked() => _open = !_open;

    // ---------------------------------------------------------------- saving

    private static long _lastFrame;

    // The game applies its own input here, so nothing is saved halfway through a frame
    private static void EveryFrame()
    {
        var now = Environment.TickCount64;
        var seconds = Math.Min((now - _lastFrame) / 1000.0, 1);   // a long hitch is not flying time
        _lastFrame = now;
        if (!_on || Program.IsEditorOpen || Program.ControlledVehicle == null || Universe.IsPaused()) return;
        _flown += seconds;
        if (_flown < _minutes * 60) return;
        _flown = 0;
        try { Save(); }
        catch (Exception e) { Log($"error: {e}"); }
    }

    private static void AfterGameLoaded() => _flown = 0;

    private static void Save()
    {
        var name = Oldest();
        if (UncompressedSave.Make(name) == null) return;   // the game has shown why
        TimedAlert.Create("Autosaved", Color.Yellow, 2);
        Log($"saved {name}");
    }

    // The first free one, or the one written longest ago
    private static string Oldest()
    {
        var oldest = "";
        var when = DateTime.MaxValue;
        for (var i = 1; i <= _keep; i++)
        {
            var name = $"autosave-{i}";
            if (GameSaves.Find(name) is not { } save) return name;
            if (save.LastUpdate >= when) continue;
            when = save.LastUpdate;
            oldest = name;
        }
        return oldest == "" ? "autosave-1" : oldest;
    }

    // ---------------------------------------------------------------- the window

    [StarMapAfterGui]
    public void OnAfterGui(double dt)
    {
        if (!_open || !_ready) return;
        if (!ConsoleStyle.BeginWindow("AutosaveSettings", "AUTOSAVE", "MOD", ref _open, new float2(430, 270) * ImGuiHelper.InterfaceScale)) return;
        ConsoleStyle.BeginBody();
        ConsoleStyle.PushWidgetStyle();
        var changed = ImGui.Checkbox("Save by itself while flying"u8, ref _on);
        ImGui.SetNextItemWidth(170 * ImGuiHelper.InterfaceScale);
        changed |= ImGui.SliderInt("minutes between saves"u8, ref _minutes, 1, 30);
        ImGui.SetNextItemWidth(170 * ImGuiHelper.InterfaceScale);
        changed |= ImGui.SliderInt("saves to keep"u8, ref _keep, 1, 10);
        _minutes = Math.Clamp(_minutes, 1, 30);
        _keep = Math.Clamp(_keep, 1, 10);
        var left = TimeSpan.FromSeconds(Math.Max(0, _minutes * 60 - _flown));
        ImGui.TextDisabled(!_on ? "Off" : $"Next save after {left:m\\:ss} of flying");
        ConsoleStyle.PopWidgetStyle();
        ConsoleStyle.EndBody();
        ConsoleStyle.EndWindow();
        if (changed) SaveSettings();
    }

    private static void SaveSettings()
    {
        try { File.WriteAllText(SettingsFile, $"on={(_on ? 1 : 0)}\nminutes={_minutes}\nkeep={_keep}\n"); }
        catch (Exception e) { Log($"the settings could not be saved: {e.Message}"); }
    }

    private static void LoadSettings()
    {
        try
        {
            if (!File.Exists(SettingsFile)) return;
            foreach (var line in File.ReadAllLines(SettingsFile))
            {
                var parts = line.Split('=');
                if (parts.Length != 2 || !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)) continue;
                if (parts[0] == "on") _on = value != 0;
                if (parts[0] == "minutes") _minutes = Math.Clamp(value, 1, 30);
                if (parts[0] == "keep") _keep = Math.Clamp(value, 1, 10);
            }
        }
        catch (Exception e) { Log($"the settings could not be read: {e.Message}"); }
    }
}

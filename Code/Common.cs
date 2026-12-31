using System.Reflection;
using HarmonyLib;

namespace Autosave;

public partial class Mod
{
    private const string ModName = "Autosave";

    private readonly IDisposable? _menuItem;

    // StarMap creates the mod and hands it its services. The Mods menu is looked up by name instead of being compiled in,
    // so the mod still loads on a StarMap without one.
    public Mod(IServiceProvider services)
    {
        try
        {
            var type = AppDomain.CurrentDomain.GetAssemblies()
                                .Select(a => a.GetType("StarMap.API.Services.IModMenuService"))
                                .FirstOrDefault(t => t != null);
            if (type == null || services.GetService(type) is not { } menu) { Log("this StarMap has no Mods menu"); return; }
            _menuItem = type.GetMethod("AddModMenuItem")?.Invoke(menu, new object[] { "Autosave", (Action)MenuClicked }) as IDisposable;
        }
        catch (Exception e) { Log($"mod menu error: {e.Message}"); }
    }

    private static MethodInfo Method(Type type, string name, params Type[] arguments) =>
        AccessTools.Method(type, name, arguments.Length == 0 ? null : arguments) ?? throw new MissingMethodException($"{type.Name}.{name}");

    private static HarmonyMethod Hook(string name) => new(typeof(Mod), name);

    private static void Log(string text) => Console.WriteLine($"[{ModName}] {text}");
}

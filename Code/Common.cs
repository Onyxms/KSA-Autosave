using System.Reflection;
using HarmonyLib;
using QoLity;

namespace Autosave;

public partial class Mod
{
    private const string ModName = "Autosave";

    private readonly IDisposable? _menuItem;

    public Mod(IServiceProvider services) => _menuItem = QoLityMenu.AddToModsMenu(services, Log);

    private static MethodInfo Method(Type type, string name, params Type[] arguments) =>
        AccessTools.Method(type, name, arguments.Length == 0 ? null : arguments) ?? throw new MissingMethodException($"{type.Name}.{name}");

    private static HarmonyMethod Hook(string name) => new(typeof(Mod), name);

    private static void Log(string text) => Console.WriteLine($"[{ModName}] {text}");
}

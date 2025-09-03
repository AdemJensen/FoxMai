using System.Reflection;
using System.Runtime.InteropServices;
using MelonLoader;

namespace FoxMai;

public class FoxMai : MelonMod
{
    public const string FoxMai_SAY = """
                                      如果你在 dnSpy / ILSpy 里看到了这行字，请从 resources 中解包 DLLs。
                                      If you see this line in dnSpy / ILSpy, please unpack the DLLs from resources.
                                      """;

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetConsoleOutputCP(uint wCodePageID);

    private void SetCoreBuildInfo(Assembly coreAssembly)
    {
        var coreBuildInfo = coreAssembly.GetType("FoxMai.Core.BuildInfo");
        var buildInfo = typeof(BuildInfo);
        foreach (var field in buildInfo.GetFields())
        {
            coreBuildInfo.GetField(field.Name)?.SetValue(null, field.GetValue(null));
        }
        coreBuildInfo.GetField("ModAssembly")?.SetValue(null, MelonAssembly);
    }

    private static MethodInfo onGUIMethod;

    public override void OnInitializeMelon()
    {
        // Prevent Chinese characters from being garbled
        SetConsoleOutputCP(65001);

        AssemblyLoader.LoadAssemblies();

        var modsAssembly = AssemblyLoader.GetAssembly(AssemblyLoader.AssemblyName.Mods);
        var coreAssembly = AssemblyLoader.GetAssembly(AssemblyLoader.AssemblyName.Core);
        SetCoreBuildInfo(coreAssembly);
        coreAssembly.GetType("FoxMai.Core.Startup")
                    .GetMethod("Initialize", BindingFlags.Public | BindingFlags.Static)
                    .Invoke(null, [modsAssembly, HarmonyInstance]);
        onGUIMethod = coreAssembly.GetType("FoxMai.Core.Startup")
                                  .GetMethod("OnGUI", BindingFlags.Public | BindingFlags.Static);
    }

    public override void OnGUI()
    {
        base.OnGUI();
        onGUIMethod?.Invoke(null, []);
    }
}

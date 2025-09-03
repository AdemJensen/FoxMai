using MelonLoader;

namespace FoxMai.Core;

public static class BuildInfo
{
    // The fields are set in `FoxMai/Main.cs` with reflection.
    // The values are from `FoxMai/BuildInfo.cs`.

    public static string Name;
    public static string Description;
    public static string Author;
    public static string Company;
    public static string Version;
    public static string GitVersion;
    public static string BuildDate;
    public static string DownloadLink;

    public static MelonAssembly ModAssembly;
}


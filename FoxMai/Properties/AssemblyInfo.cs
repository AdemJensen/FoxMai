using System.Reflection;
using MelonLoader;

[assembly: AssemblyTitle(FoxMai.BuildInfo.Description)]
[assembly: AssemblyDescription(FoxMai.BuildInfo.Description)]
[assembly: AssemblyCompany(FoxMai.BuildInfo.Company)]
[assembly: AssemblyProduct(FoxMai.BuildInfo.Name)]
[assembly: AssemblyCopyright("Created by " + FoxMai.BuildInfo.Author)]
[assembly: AssemblyTrademark(FoxMai.BuildInfo.Company)]
[assembly: AssemblyVersion(FoxMai.BuildInfo.Version)]
[assembly: AssemblyFileVersion(FoxMai.BuildInfo.GitVersion)]
[assembly: MelonInfo(typeof(FoxMai.FoxMai), FoxMai.BuildInfo.Name, FoxMai.BuildInfo.GitVersion, FoxMai.BuildInfo.Author, FoxMai.BuildInfo.DownloadLink)]
[assembly: MelonColor()]
[assembly: HarmonyDontPatchAll]

// Create and Setup a MelonGame Attribute to mark a Melon as Universal or Compatible with specific Games.
// If no MelonGame Attribute is found or any of the Values for any MelonGame Attribute on the Melon is null or empty it will be assumed the Melon is Universal.
// Values for MelonGame Attribute can be found in the Game's app.info file or printed at the top of every log directly beneath the Unity version.
[assembly: MelonGame(null, null)]

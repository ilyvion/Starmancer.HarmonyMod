using System.Reflection;
using HarmonyLib;
using Starmancer.Engine.Unity;

namespace HarmonyMod.Patches;

[HarmonyPatch(typeof(VersionNumber_MonoBehaviour), "Start")]
internal static class VersionPatch
{
    private static void Postfix(VersionNumber_MonoBehaviour __instance)
    {
        var harmonyVersion = typeof(Harmony).Assembly.GetName().Version;
        var modVersion = Assembly.GetExecutingAssembly().GetName().Version;
        __instance.text.text += $"\nHarmony: Lib v{harmonyVersion}, Mod v{modVersion}";
    }
}

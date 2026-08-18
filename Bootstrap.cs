using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace HarmonyMod;

internal static class Bootstrap
{
    private static bool hasRun_;

    internal static void Run()
    {
        if (hasRun_)
        {
            return;
        }

        hasRun_ = true;
        Debug.Log("HarmonyMod: patching...");
        try
        {
            new Harmony("HarmonyMod").PatchAll(Assembly.GetExecutingAssembly());
            Debug.Log("HarmonyMod: patched.");
        }
        catch (Exception e)
        {
            Debug.Log("HarmonyMod: patching failed:");
            Debug.LogException(e);
        }
    }
}

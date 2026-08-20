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

        InitializeMods();
    }

    // Runs after every assembly is loaded, so we can assume all types to ever implement
    // IModInitializer is already in the AppDomain.
    private static void InitializeMods()
    {
        var initializerType = typeof(IModInitializer);
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (var type in GetLoadableTypes(assembly))
            {
                if (type.IsAbstract || type.IsInterface || !initializerType.IsAssignableFrom(type))
                {
                    continue;
                }

                try
                {
                    ((IModInitializer)Activator.CreateInstance(type)).Initialize();
                }
                catch (Exception e)
                {
                    Debug.Log($"HarmonyMod: mod initializer '{type.FullName}' failed:");
                    Debug.LogException(e);
                }
            }
        }
    }

    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException e)
        {
            return e.Types.Where(type => type is not null);
        }
    }
}

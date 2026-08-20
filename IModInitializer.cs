namespace HarmonyMod;

/// <summary>
/// Implement this on a public type with a public parameterless constructor to be
/// notified once HarmonyMod has finished bootstrapping. The type is discovered by
/// scanning all loaded assemblies, so no registration step is required beyond
/// implementing the interface.
/// </summary>
public interface IModInitializer
{
    void Initialize();
}

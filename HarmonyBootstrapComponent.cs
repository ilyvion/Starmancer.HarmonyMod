using Starmancer.Agent.Components;
using Starmancer.Engine;

namespace HarmonyMod;

public sealed class HarmonyBootstrapComponent : AgentComponent
{
    public HarmonyBootstrapComponent()
    {
        Bootstrap.Run();
    }

    public override AgentComponent CopyComponent() => new HarmonyBootstrapComponent();

    protected override ListOfObjects<AgentEventRegistrationData> GetAllEventsToRegister() => [];
}

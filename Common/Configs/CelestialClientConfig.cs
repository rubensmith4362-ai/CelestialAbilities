using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace CelestialAbilities.Common.Configs;

public sealed class CelestialClientConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [Header("Personal interface")]
    [DefaultValue(true)]
    [Label("Ability notifications")]
    [Tooltip("Personal visual preference only; the server may still require notifications.")]
    public bool Notifications = true;

    [Range(0, 100)]
    [Slider]
    [DefaultValue(100)]
    [Label("Personal particle intensity")]
    [Tooltip("Client-only particle preference. Cannot increase effects beyond server limits.")]
    public int ParticleIntensity = 100;

    [DefaultValue(true)]
    [Label("Touch controls")]
    [Tooltip("Shows the mobile ability buttons. This setting is ignored on dedicated servers.")]
    public bool TouchControls = true;

    [DefaultValue(true)]
    [Label("Button rearrangement")]
    [Tooltip("Allows local rearrangement of equipped ability buttons.")]
    public bool ButtonRearrangement = true;
}

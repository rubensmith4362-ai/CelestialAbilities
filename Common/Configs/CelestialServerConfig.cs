using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace CelestialAbilities.Common.Configs;

public sealed class CelestialServerConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ServerSide;

    [Header("General")]
    [Label("Enable ability system")]
    [Tooltip("Enables or disables all Celestial Abilities gameplay. Server authority is always enforced.")]
    [DefaultValue(true)]
    public bool Enabled = true;

    [Label("Server mode")]
    [Tooltip("FullAbilities grants every ability. Other modes enable restrictions configured below.")]
    [DefaultValue(ServerMode.FullAbilities)]
    public ServerMode Mode = ServerMode.FullAbilities;

    [Label("Enable all abilities")]
    [Tooltip("Adds every catalog ability to the server availability set.")]
    [DefaultValue(true)]
    public bool AllAbilitiesEnabled = true;

    [Range(1, 20)]
    [Slider]
    [DefaultValue(4)]
    [Label("Maximum equipped abilities")]
    [Tooltip("Maximum number of abilities a player may equip. Default: 4.")]
    public int MaxEquippedAbilities = 4;

    [Header("Cooldowns")]
    [DefaultValue(true)]
    [Label("Enable cooldowns")]
    [Tooltip("Controls server-side cooldown enforcement.")]
    public bool CooldownsEnabled = true;

    [Range(0.1f, 10f)]
    [Increment(0.1f)]
    [Slider]
    [DefaultValue(1f)]
    [Label("Cooldown multiplier")]
    [Tooltip("Multiplies every server cooldown. 1.0 is normal.")]
    public float CooldownMultiplier = 1f;

    [Header("Gameplay")]
    [Range(0.1f, 10f)]
    [Increment(0.1f)]
    [Slider]
    [DefaultValue(true)]
    [Label("Projectile effects")]
    [Tooltip("Allows abilities to create server-controlled projectiles.")]
    public bool ProjectileEffectsEnabled = true;

    [Range(0.1f, 10f)]
    [Increment(0.1f)]
    [Slider]
    [DefaultValue(1f)]
    [Label("Damage multiplier")]
    [Tooltip("Server-controlled ability damage multiplier. Default: 1.0.")]
    public float DamageMultiplier = 1f;

    [Range(1, 100)]
    [Slider]
    [DefaultValue(30)]
    [Label("Maximum active mod projectiles per player")]
    [Tooltip("Caps server-authoritative celestial projectiles for each player.")]
    public int ProjectileLimitPerPlayer = 30;

    [Range(0.1f, 10f)]
    [Increment(0.1f)]
    [Slider]
    [DefaultValue(1f)]
    [Label("Ability duration multiplier")]
    [Tooltip("Scales the duration of status and temporary ability effects.")]
    public float AbilityDurationMultiplier = 1f;

    [DefaultValue(true)]
    [Label("Visual effects")]
    [Tooltip("Enables server-synchronized visual effects.")]
    public bool VisualEffectsEnabled = true;

    [Header("Multiplayer")]
    [DefaultValue(true)]
    [Label("Server-authoritative activation")]
    [Tooltip("All activation requests are validated by the server.")]
    public bool ServerAuthoritativeActivation = true;

    [DefaultValue(true)]
    [Label("Multiplayer synchronization")]
    [Tooltip("Synchronizes configuration, loadouts, cooldowns, and authorized effects.")]
    public bool MultiplayerSyncEnabled = true;

    [DefaultValue(true)]
    [Label("Player loadouts")]
    [Tooltip("Allows players to submit and save valid ability loadouts.")]
    public bool PlayerLoadoutsEnabled = true;

    [DefaultValue(true)]
    [Label("Validate loadouts")]
    [Tooltip("Rejects duplicates, unavailable abilities, and oversized loadouts.")]
    public bool PlayerLoadoutValidation = true;

    [DefaultValue(true)]
    [Label("Reset invalid loadouts")]
    [Tooltip("Automatically replaces invalid saved loadouts with valid defaults.")]
    public bool ResetInvalidLoadouts = true;

    [Header("Permissions and compatibility")]
    [DefaultValue(true)]
    [Label("Require host permission for server settings")]
    [Tooltip("Only the host may change server-side gameplay settings.")]
    public bool HostOnlyServerConfig = true;

    [DefaultValue(true)]
    [Label("Compatible version checks")]
    [Tooltip("Rejects activation packets from incompatible mod protocol versions.")]
    public bool CompatibleVersionChecks = true;

    [Header("Performance")]
    [Range(1, 120)]
    [Slider]
    [DefaultValue(60)]
    [Label("Effect update limit")]
    [Tooltip("Maximum synchronized visual/effect updates per second.")]
    public int EffectUpdateLimit = 60;

    [Range(0, 100)]
    [Slider]
    [DefaultValue(100)]
    [Label("Particle intensity")]
    [Tooltip("Percentage of particles generated for server effects.")]
    public int ParticleIntensity = 100;

    [DefaultValue(true)]
    [Label("Cleanup temporary effects")]
    [Tooltip("Cleanly removes expired cooldown, effect, and projectile state.")]
    public bool CleanupTemporaryEffects = true;

    [Header("Notifications")]
    [DefaultValue(true)]
    [Label("Ability notifications")]
    [Tooltip("Shows ability activation and rejection notifications.")]
    public bool AbilityNotifications = true;

    [Header("Ability availability")]
    [Tooltip("Individual restrictions are not grants. FullAbilities mode ignores an entry that is false only through explicit restrictions.")]
    public AbilityAvailability Availability = new();

    [Header("Individual cooldown overrides")]
    [Tooltip("Multiplier override for one ability. 1.0 uses the global cooldown multiplier.")]
    public AbilityCooldownOverrides CooldownOverrides = new();
}

public sealed class AbilityAvailability
{
    [DefaultValue(true)] public bool Offensive = true;
    [DefaultValue(true)] public bool Defensive = true;
    [DefaultValue(true)] public bool Movement = true;
    [DefaultValue(true)] public bool Special = true;
    [DefaultValue(true)] public bool Ultimate = true;

    [DefaultValue(true)] public bool CelestialBeam = true;
    [DefaultValue(true)] public bool MeteorCrash = true;
    [DefaultValue(true)] public bool StarSeeker = true;
    [DefaultValue(true)] public bool VoidExplosion = true;
    [DefaultValue(true)] public bool CrystalBarrage = true;
    [DefaultValue(true)] public bool CelestialShield = true;
    [DefaultValue(true)] public bool AstralBarrier = true;
    [DefaultValue(true)] public bool PhaseShift = true;
    [DefaultValue(true)] public bool DivineRecovery = true;
    [DefaultValue(true)] public bool LightningDash = true;
    [DefaultValue(true)] public bool CelestialFlight = true;
    [DefaultValue(true)] public bool GravityBreak = true;
    [DefaultValue(true)] public bool PhantomStep = true;
    [DefaultValue(true)] public bool StarfallStorm = true;
    [DefaultValue(true)] public bool VoidCollapse = true;
    [DefaultValue(true)] public bool SolarDominion = true;
    [DefaultValue(true)] public bool AstralVortex = true;
    [DefaultValue(true)] public bool CosmicAnnihilation = true;
    [DefaultValue(true)] public bool UniversalJudgment = true;
    [DefaultValue(true)] public bool AbsoluteGenesis = true;
}

public sealed class AbilityCooldownOverrides
{
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float CelestialBeam = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float MeteorCrash = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float StarSeeker = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float VoidExplosion = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float CrystalBarrage = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float CelestialShield = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float AstralBarrier = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float PhaseShift = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float DivineRecovery = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float LightningDash = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float CelestialFlight = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float GravityBreak = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float PhantomStep = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float StarfallStorm = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float VoidCollapse = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float SolarDominion = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float AstralVortex = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float CosmicAnnihilation = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float UniversalJudgment = 1f;
    [Range(0.1f, 10f)] [DefaultValue(1f)] public float AbsoluteGenesis = 1f;
}

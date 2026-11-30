namespace CelestialAbilities;

public enum AbilityCategory : byte
{
    Offensive,
    Defensive,
    Movement,
    Special,
    Ultimate
}

public enum ServerMode : byte
{
    FullAbilities,
    LimitedAbilities,
    AbilityList,
    Disabled
}

public sealed class AbilityDefinition
{
    public AbilityDefinition(string id, string name, AbilityCategory category, int baseCooldownTicks, float baseDamage)
    {
        Id = id;
        Name = name;
        Category = category;
        BaseCooldownTicks = baseCooldownTicks;
        BaseDamage = baseDamage;
    }

    public string Id { get; }
    public string Name { get; }
    public AbilityCategory Category { get; }
    public int BaseCooldownTicks { get; }
    public float BaseDamage { get; }
}

public static class AbilityCatalog
{
    public static readonly AbilityDefinition[] All =
    {
        new("celestial_beam", "Celestial Beam", AbilityCategory.Offensive, 30, 45),
        new("meteor_crash", "Meteor Crash", AbilityCategory.Offensive, 180, 90),
        new("star_seeker", "Star Seeker", AbilityCategory.Offensive, 45, 55),
        new("void_explosion", "Void Explosion", AbilityCategory.Offensive, 240, 120),
        new("crystal_barrage", "Crystal Barrage", AbilityCategory.Offensive, 90, 65),
        new("celestial_shield", "Celestial Shield", AbilityCategory.Defensive, 300, 0),
        new("astral_barrier", "Astral Barrier", AbilityCategory.Defensive, 360, 0),
        new("phase_shift", "Phase Shift", AbilityCategory.Defensive, 180, 0),
        new("divine_recovery", "Divine Recovery", AbilityCategory.Defensive, 600, 0),
        new("lightning_dash", "Lightning Dash", AbilityCategory.Movement, 60, 20),
        new("celestial_flight", "Celestial Flight", AbilityCategory.Movement, 480, 0),
        new("gravity_break", "Gravity Break", AbilityCategory.Movement, 240, 35),
        new("phantom_step", "Phantom Step", AbilityCategory.Movement, 90, 25),
        new("starfall_storm", "Starfall Storm", AbilityCategory.Special, 420, 110),
        new("void_collapse", "Void Collapse", AbilityCategory.Special, 480, 130),
        new("solar_dominion", "Solar Dominion", AbilityCategory.Special, 540, 150),
        new("astral_vortex", "Astral Vortex", AbilityCategory.Special, 450, 140),
        new("cosmic_annihilation", "Cosmic Annihilation", AbilityCategory.Ultimate, 1800, 300),
        new("universal_judgment", "Universal Judgment", AbilityCategory.Ultimate, 2400, 400),
        new("absolute_genesis", "Absolute Genesis", AbilityCategory.Ultimate, 3000, 500)
    };

    public static AbilityDefinition? Find(string id)
    {
        foreach (var ability in All)
            if (ability.Id == id)
                return ability;
        return null;
    }
}

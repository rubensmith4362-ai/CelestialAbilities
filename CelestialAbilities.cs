using System.IO;
using CelestialAbilities.Common.Configs;
using Terraria;
using Terraria.ModLoader;

namespace CelestialAbilities;

public sealed partial class CelestialAbilities : Mod
{
    internal const byte ProtocolVersion = 1;

    public override void Load()
    {
        if (!Main.dedServ)
            Logger.Info("Celestial Abilities loaded with the local client interface.");
    }

    public override void HandlePacket(BinaryReader reader, int whoAmI)
    {
        PacketRouter.Handle(this, reader, whoAmI);
    }
}

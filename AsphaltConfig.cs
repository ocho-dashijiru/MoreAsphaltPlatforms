using Terraria.ModLoader.Config;
using System.ComponentModel;

namespace MoreAsphaltPlatforms
{
    public class AsphaltConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ServerSide;

        [Label("Platform Speed Factor")]
        [DefaultValue(1.0f)]
        [Range(0f, 5.0f)]
        public float SpeedFactor;
    }
}

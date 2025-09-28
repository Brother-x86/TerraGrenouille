using Terraria.ModLoader.Config;
using System.ComponentModel; // pour [DefaultValue]

namespace TerraGrenouille
{
    public class TerraConfig : ModConfig
    {
        // La config est côté client (chaque joueur peut activer/désactiver)
        public override ConfigScope Mode => ConfigScope.ClientSide;

        [Label("Activer le boost Cuisses de grenouille sur les Bottes de Terra")]
        [DefaultValue(true)]
        public bool EnableFrogLegBoost { get; set; }
    }
}

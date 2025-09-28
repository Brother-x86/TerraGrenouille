using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerraGrenouille
{
    public class TerraFusionGlobal : GlobalItem
    {
        public override void UpdateAccessory(Item item, Player player, bool hideVisual)
        {
            // Vérifie si l’accessoire est bien les Bottes de Terra
            if (item.type == ItemID.TerrasparkBoots)
            {
                // Récupère la configuration
                TerraConfig config = ModContent.GetInstance<TerraConfig>();

                if (config.EnableFrogLegBoost)
                {
                    // ⚡ Effet "Cuisses de grenouille" appliqué
                    player.jumpSpeedBoost += 1.0f; // vitesse verticale accrue
                    player.autoJump = false;        // saut automatique
                    player.jumpBoost = true;       // hauteur de saut augmentée
                }
            }
        }
    }
}

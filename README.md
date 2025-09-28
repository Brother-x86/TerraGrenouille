Mod qui ajoute aux Bottes de Terra l’effet des Cuisses de grenouille.
Un bouton dans la config permet d’activer/désactiver le boost.

Activer le boost vertical Cuisses de grenouille sur les Bottes de Terra

# howto modify the boost ?

Dans le fichier `TerraFusionGlobal.cs`` , il ya ces paramètres que l'on peut éditer

```
                    // ⚡ Effet "Cuisses de grenouille" appliqué
                    player.jumpSpeedBoost += 1.0f; // vitesse verticale accrue
                    player.autoJump = false;        // saut automatique
                    player.jumpBoost = true;       // hauteur de saut augmentée
```

a priori, chatGpt explique que le bonus des bottes de grenouilles c'est `2.4f`, moi j'ai mis moins car je trouve ça trop rapide.

On peut aussi activer l'autojump pour que les bottes terra soient exactement comme des bottes de grenouilles.
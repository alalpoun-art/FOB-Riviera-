# Mise en place du personnage jouable — FOB RIVIERA

## Contrôles clavier/souris
- ZQSD ou WASD : déplacement (selon la disposition configurée dans Unity)
- Souris : caméra
- Maj gauche : courir
- Espace : sauter
- Échap : libérer la souris ; clic gauche : reprendre le contrôle

## Installation dans la scène Unity
1. Laisser Unity terminer la compilation.
2. Dans la Hierarchy, créer un GameObject vide nommé `PLAYER`.
3. Le placer sur une zone de terrain plate, au-dessus du sol (par exemple Y = hauteur du terrain + 1).
4. Ajouter un composant `Character Controller`.
5. Régler le Character Controller : Height = 1.8, Radius = 0.35, Center Y = 0.9.
6. Ajouter le script `FOBThirdPersonController` au même GameObject.
7. Sélectionner la caméra principale et la glisser dans le champ Camera Transform du script.
8. Vérifier que la caméra principale porte le tag `MainCamera`.
9. Appuyer sur Play.

## Important
Ce contrôleur utilise l'ancien Input Manager Unity (axes Horizontal, Vertical, Mouse X, Mouse Y et bouton Jump). Si le projet est réglé sur le seul Input System package, choisir temporairement `Both` dans Edit > Project Settings > Player > Active Input Handling, puis redémarrer Unity.

Ce commit ajoute le contrôleur, mais ne modifie pas automatiquement la scène : le GameObject PLAYER et l'assignation de caméra doivent être faits dans l'éditeur Unity. Le script doit être testé dans la scène avant d'ajouter la conduite des véhicules.

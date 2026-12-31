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

## Ajouter le corps humanoïde de test
1. Laisser Unity compiler le nouveau script `FOBHumanoidTestVisual`.
2. Arrêter Play et sélectionner `PLAYER` dans la Hierarchy.
3. Supprimer ou désactiver l'ancien enfant visuel `Corps` pour éviter de superposer deux corps.
4. Ajouter le composant `FOBHumanoidTestVisual` sur `PLAYER`, à côté de `FOBThirdPersonController`.
5. Appuyer sur Play : le script crée un corps humanoïde provisoire (tête, torse, bras, mains, jambes et pieds) et anime les membres pendant la marche, la course et le saut.

Ce corps est un blockout procédural destiné à tester les proportions et les mouvements. Ce n'est pas encore un modèle humain réaliste avec squelette Humanoid, vêtements détaillés ou animations mocap. Ces éléments nécessiteront un véritable modèle 3D riggé et seront ajoutés ensuite.

## Important
Le contrôleur utilise l'ancien Input Manager Unity (axes Horizontal, Vertical, Mouse X, Mouse Y et bouton Jump). Si le projet est réglé sur le seul Input System package, choisir temporairement `Both` dans Edit > Project Settings > Player > Active Input Handling, puis redémarrer Unity.

Le GameObject PLAYER et l'assignation de caméra doivent être configurés dans l'éditeur Unity. Le code ajouté sur GitHub n'est pas considéré comme validé tant qu'il n'a pas été compilé et testé dans la scène.

# Aperçu technique — FOB RIVIERA

## Socle technique
- Unity 6.7 LTS, version de référence `6000.2.11f1`.
- Universal Render Pipeline (URP).
- C# pour les systèmes de jeu.
- Git pour le versionnement.
- Cible initiale : PC Windows.

## Échelle du monde
L’objectif de conception est une région de 150 000 m × 150 000 m. Cette taille ne doit pas être représentée par une seule scène monolithique chargée en permanence.

### Architecture recommandée
- Découper la région en secteurs.
- Charger/décharger les secteurs selon la position du joueur.
- Séparer les données persistantes des objets temporaires de scène.
- Utiliser des niveaux de détail (LOD) et des distances de simulation adaptées.
- Limiter les objets actifs, les ombres coûteuses et les textures haute résolution.
- Tester le streaming sur une zone réduite avant d’étendre le système.

## Unités et coordonnées
Unity utilise par défaut 1 unité = 1 mètre dans les scènes 3D. La configuration centrale définit les dimensions cibles en mètres. Pour un monde très vaste, les systèmes de positionnement devront limiter les problèmes de précision des flottants, par exemple avec une origine flottante ou des coordonnées de secteur.

## Terrain
Le terrain doit être validé avant d’être considéré comme fiable :
1. Vérifier la résolution, le format et l’ordre des octets des données d’altitude.
2. Vérifier les valeurs min/max et la plage verticale attendue.
3. Contrôler l’orientation des tuiles.
4. Contrôler les raccords sur les quatre côtés de chaque tuile.
5. Importer une petite zone de test et vérifier visuellement le relief.
6. Mesurer le coût mémoire et les performances.

Ne pas supposer que les données d’altitude précédemment préparées sont correctes simplement parce qu’elles s’importent.

## Organisation logicielle proposée
- `Scripts/Runtime/Core` : configuration et services fondamentaux.
- `Scripts/Runtime/World` : secteurs, streaming et monde.
- `Scripts/Runtime/Player` : joueur et interactions.
- `Scripts/Runtime/Vehicles` : véhicules.
- `Scripts/Runtime/AI` : circulation et population.
- `Scripts/Runtime/Economy` : économie et propriétés.
- `Scripts/Editor` : outils réservés à l’éditeur Unity.

## Contraintes matérielles
La machine de développement annoncée dispose de 8 Go de RAM. Il faut donc travailler par petites scènes, limiter les applications ouvertes, éviter les imports massifs et surveiller la mémoire de l’éditeur. Les réglages graphiques et la taille des données doivent être validés par profilage.

## Qualité et validation
Chaque système doit avoir une responsabilité claire, des paramètres configurables, des contrôles d’erreur, une procédure de test, une documentation d’utilisation et un état réel (prototype, testé, validé).

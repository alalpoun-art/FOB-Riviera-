# Génération du monde FOB RIVIERA

## Ce que produit le générateur
Le menu Unity **FOB RIVIERA > World > 1 - Generate 150 km world (16 terrain tiles)** crée un blockout procédural déterministe de 150 × 150 km, découpé en 4 × 4 tuiles de 37,5 km. Les bords sont calculés à partir des mêmes coordonnées globales afin d'assurer une continuité mathématique entre les tuiles.

Le relief est fictif : une côte irrégulière au sud, des plaines littorales, des vallées et un massif montagneux vers l'intérieur/nord. Il ne s'agit pas d'une reproduction géographique précise de la Côte d'Azur.

## Créer la scène de départ
1. Ouvrir le projet Unity 6.7 LTS en template Universal 3D.
2. Copier le dossier `Assets/FOB_Riviera` du dépôt dans le dossier `Assets` du projet.
3. Attendre la compilation des scripts.
4. Dans Unity, choisir **FOB RIVIERA > World > 2 - Create starter scene**.
5. Choisir **FOB RIVIERA > World > 1 - Generate 150 km world (16 terrain tiles)**.
6. Enregistrer la scène après génération.

## Réglages initiaux
- Monde cible : 150 000 × 150 000 mètres.
- Découpage : 4 × 4 tuiles.
- Taille d'une tuile : 37 500 × 37 500 mètres.
- Résolution initiale par tuile : 257 × 257.
- Niveau de la mer : 0 m.
- Altitude générée : environ -120 à 2 100 m.

## Limites importantes
- C'est un blockout procédural pour établir l'échelle et tester le pipeline. Ce n'est pas encore un paysage réaliste final.
- Les terrains de 37,5 km sont très grands : 257 échantillons par côté donnent un relief grossier. Il faudra passer à un système de sous-tuiles plus petites et/ou une résolution plus élevée après tests de mémoire et de performances.
- Le générateur crée une surface d'eau simple, sans vagues, transparence, écume ni physique maritime.
- Il ne crée pas de villes, bâtiments, routes, arbres, végétation, textures détaillées ou objets de gameplay.
- La génération doit être testée dans l'éditeur Unity. Le code publié n'a pas été compilé ici dans Unity.
- La génération supprime et recrée les assets TerrainData dans `Assets/FOB_Riviera/Terrain/Generated`. Ne pas y placer de ressources manuelles.
- Sauvegarder la scène après génération pour conserver les objets créés.

## Prochaine étape après validation
Valider les raccords et le relief dans Unity, puis subdiviser les grandes tuiles en unités de streaming plus petites. Ajouter ensuite les matériaux, routes, cours d'eau, zones urbaines et points d'intérêt à partir de données de conception dédiées.

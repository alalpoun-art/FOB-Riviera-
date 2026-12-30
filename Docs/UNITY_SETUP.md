# Mise en route Unity — FOB RIVIERA

## Version cible
Unity 6.7 LTS, référence `6000.2.11f1`, avec le template **Universal 3D**.

## Importer les fichiers
Récupérer le dossier `Assets/FOB_Riviera` depuis le dépôt dans le dossier `Assets` du projet Unity. Laisser Unity compiler les scripts. En cas d'erreur, ouvrir la Console et traiter les erreurs rouges avant de continuer.

## Créer la configuration du monde
1. Dans la fenêtre Project, faire clic droit dans un dossier de données.
2. Choisir **Create > FOB RIVIERA > World Config**.
3. Nommer l'asset `FOB_WorldConfig`.
4. Garder la taille cible 150000 × 150000 mètres.
5. Le découpage initial est de 4 × 4 secteurs, soit 37500 mètres de côté par secteur.

## Ajouter le bootstrap
1. Créer un GameObject vide dans la scène et le nommer `FOB_GameBootstrap`.
2. Ajouter le composant `FOBGameBootstrap`.
3. Glisser l'asset `FOB_WorldConfig` dans le champ World Config.
4. Lancer Play et vérifier le résumé dans la Console.

## Tester le repérage des secteurs
1. Créer un GameObject nommé `FOB_SectorTracker`.
2. Ajouter `FOBWorldSectorTracker`.
3. Assigner le même asset World Config.
4. Assigner le Transform du joueur ou, pour un premier test, un cube.
5. Déplacer le cube dans la zone de coordonnées X/Z comprises entre 0 et 150000.
6. La Console doit signaler les changements de secteur.

## Limites de cette première version
- Le tracker détecte les changements de secteur, mais ne charge ni ne décharge de scènes.
- Aucun terrain n'est créé par ces scripts.
- La carte 150 × 150 km n'est pas encore construite.
- La conversion des positions suppose une origine du monde en (0, 0, 0) et des coordonnées positives X/Z.
- Cette étape doit être compilée et testée dans l'éditeur Unity avant d'être étendue.

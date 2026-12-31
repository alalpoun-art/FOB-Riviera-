# FOB RIVIERA — Cahier des charges général
Version 0.2 — 31 décembre 2026

## 1. Vision du projet
FOB RIVIERA est un jeu d'action et d'exploration en monde ouvert, à l'ambiance réaliste, situé dans une région fictive inspirée de la Côte d'Azur. Le joueur doit pouvoir explorer librement les villes, villages, campagnes, littoraux et espaces maritimes, conduire différents véhicules, développer ses activités et acquérir des propriétés.

Le présent document fixe les objectifs fonctionnels et techniques. Il ne signifie pas que les fonctionnalités sont déjà développées.

## 2. Plateformes cibles
- Cible de développement initiale : PC Windows.
- Portages prévus : Android et iOS.
- Consoles envisagées : PlayStation, Xbox et Nintendo, sous réserve d'accès développeur, de compatibilité technique et de certification constructeur.

Le projet doit limiter les dépendances propres à une plateforme et séparer les actions de gameplay des périphériques d'entrée.

## 3. Monde ouvert
### 3.1 Carte
- Monde cible : 150 × 150 km.
- Conserver la carte et les systèmes de génération existants.
- Prévoir des zones urbaines, villages, campagnes, espaces naturels, littoral et zones maritimes.
- Prévoir des routes, chemins, ponts, infrastructures et liaisons entre les localités.

### 3.2 Localités
Localités actuellement prévues dans le projet :
- Belle-Rive
- Port-Azur
- Saint-Lys-des-Mers
- Cap-Roselin
- Baie-des-Pins
- Valcèdre
- Vieux-Cèdre
- Mont-Roc

Les quartiers, routes et bâtiments doivent être vérifiés dans Unity avant validation définitive.

### 3.3 Environnement vivant
Objectifs à développer progressivement :
- circulation routière et véhicules pilotés par l'IA ;
- piétons et population ;
- animaux ;
- météo et cycle jour/nuit ;
- saisons et événements saisonniers ;
- activités et événements locaux.

## 4. Personnage et contrôles
### 4.1 Contrôles et animations
- Déplacement à pied : marche, course, saut et collisions.
- Caméra troisième personne configurable.
- Interactions contextuelles.
- Animations : locomotion, arrêt, saut, atterrissage, interaction et transitions.
- Commandes clavier/souris, manette et commandes tactiles.
- Interface et commandes adaptées à la taille de l'écran.

### 4.2 Création complète du personnage
Le jeu doit proposer un véritable menu de création de personnage, accessible avant le début de l'aventure, avec aperçu 3D en temps réel. Le premier modèle de référence à préparer sera un homme réaliste. Le système devra ensuite proposer plusieurs personnages prédéfinis, masculins et féminins.

**Identité et apparence**
- choix du sexe / modèle masculin ou féminin ;
- sélection de personnages prédéfinis avec apparences distinctes ;
- prénom et nom du personnage ;
- âge apparent ;
- personnalisation du visage : forme générale, mâchoire, menton, nez, oreilles, yeux et sourcils ;
- couleur des yeux, teint et détails de peau ;
- barbe, moustache et pilosité ;
- cicatrices, grains de beauté et tatouages.

**Morphologie**
- taille et corpulence ;
- largeur des épaules, poitrine, taille et hanches ;
- proportions des bras et des jambes ;
- musculature et posture ;
- réglages encadrés pour conserver des proportions et des animations compatibles.

**Cheveux et pilosité**
- choix de coiffures variées : courtes, longues, bouclées, crépues et autres styles ;
- couleurs, mèches et dégradés ;
- choix et réglage de la barbe et de la moustache.

**Vêtements et accessoires**
- hauts, pantalons, shorts, sous-vêtements, chaussures, vestes et manteaux ;
- lunettes, casquettes, chapeaux, bijoux, montres, sacs et autres accessoires ;
- choix des couleurs et variantes lorsque les éléments le permettent ;
- possibilité de changer les vêtements indépendamment du corps et du visage.

**Personnalité et voix**
- choix d'une voix et de sa tonalité ;
- traits de personnalité et style de vie, si ces choix ont des conséquences définies dans le gameplay ;
- origine fictive ou biographie facultative, sans imposer de caractéristique au joueur.

**Aperçu, sauvegarde et modification**
- aperçu 3D du personnage avec rotation à 360 degrés ;
- zoom sur le visage et le corps ;
- aperçu des vêtements et accessoires ;
- plusieurs emplacements de personnages sauvegardés ;
- validation de la création avant de commencer l'aventure ;
- possibilité de modifier ultérieurement certains éléments chez des professionnels ou dans des lieux adaptés du monde (coiffeur, boutique, salon spécialisé).

### 4.3 Évolution physique pendant le jeu
Prévoir, à développer et équilibrer :
- prise et perte de poids selon des mécaniques de jeu clairement définies ;
- développement ou diminution de la musculature selon les activités ;
- vieillissement visuel si cette fonctionnalité est retenue ;
- salissures, blessures et marques visuelles ;
- évolution de l'apparence sans casser les vêtements, le squelette, les collisions ou les animations.

### 4.4 Exigences techniques et validation
- système modulaire permettant d'ajouter des modèles, coiffures, vêtements et accessoires sans refaire le menu ;
- séparation entre données de personnalisation, modèle 3D, animations et interface ;
- compatibilité à préparer pour PC, Android, iOS et une éventuelle adaptation aux consoles ;
- contrôles et interface adaptés à chaque plateforme ;
- sauvegarde fiable des choix de création ;
- modèles 3D et animations à importer, configurer et tester dans Unity.

Critères de validation : pas de traversée du sol, caméra stable, commandes cohérentes, animations raccordées, personnalisation visible correctement en jeu et performances acceptables. Les fonctionnalités décrites ici sont des objectifs à développer : elles ne sont pas considérées comme déjà réalisées.

## 5. Véhicules et transport
Familles visées :
- voitures : citadines, berlines, sportives, utilitaires et 4x4 ;
- motos ;
- camions et véhicules de service ;
- bateaux ;
- avions et hélicoptères.

Fonctions communes à prévoir :
- entrée et sortie du véhicule ;
- conduite et caméra ;
- collisions et dégâts ;
- carburant et stations-service ;
- achat, vente et propriété des véhicules ;
- trafic IA pour les véhicules compatibles.

Les véhicules seront introduits par étapes. La première bêta doit se limiter à un petit ensemble de véhicules testés.

## 6. Économie et activités
- monnaie de jeu et portefeuille ;
- banques et comptes ;
- commerces et services ;
- emplois et revenus ;
- achat et revente de biens ;
- dépenses d'exploitation, entretien et carburant ;
- missions et activités générant des revenus.

Les règles économiques devront être équilibrées et persistées dans les sauvegardes.

## 7. Immobilier et construction
- achat, vente et location de terrains ;
- achat et location de maisons et bâtiments ;
- propriétés spéciales et îles privées ;
- terrains constructibles ;
- construction et amélioration de bâtiments ;
- patrimoine historique et propriétés prestigieuses accessibles selon des conditions de progression.

Chaque bien devra disposer d'un identifiant, d'un prix, d'un statut de propriété et de règles d'accès.

## 8. Missions et progression
- objectifs principaux et secondaires ;
- activités libres ;
- progression et déblocage de contenus ;
- récompenses et réputation, si retenues dans le système de progression ;
- sauvegarde de la progression.

## 9. Multijoueur
Le multijoueur est une possibilité à étudier dans une phase dédiée. Avant tout développement, il faudra définir le nombre de joueurs, le modèle réseau, les serveurs, la persistance, la sécurité et les coûts d'exploitation. Il ne fait pas partie des critères de la première bêta solo.

## 10. Interface et accessibilité
- menus principaux et pause ;
- HUD de jeu ;
- carte et navigation ;
- inventaire et portefeuille ;
- menus de véhicules et propriétés ;
- paramètres graphiques, audio et commandes ;
- sous-titres et options de lisibilité ;
- interface tactile spécifique au mobile ;
- menu de création de personnage complet avec aperçu 3D.

## 11. Exigences techniques
- architecture modulaire et maintenable ;
- systèmes de gameplay indépendants des périphériques ;
- chargement progressif du monde et gestion des zones ;
- optimisation mémoire, CPU et GPU ;
- qualité graphique réglable selon la plateforme ;
- sauvegardes robustes ;
- gestion des erreurs et journalisation ;
- contrôle de version Git et commits cohérents.

Le matériel cible doit inclure des configurations PC modestes ; les budgets de mémoire et de performances seront mesurés en jeu avant d'être figés.

## 12. Phasage et critères de livraison
### Phase A — Prototype jouable
- personnage et caméra fonctionnels ;
- déplacement, course, saut et collisions ;
- zone de test terrestre stable ;
- une interaction simple ;
- sauvegarde minimale.

### Phase B — Première bêta
- exploration d'une portion représentative du monde ;
- plusieurs véhicules terrestres pilotables ;
- premières activités et missions ;
- première économie simple ;
- achat d'une parcelle de test ;
- interface et paramètres essentiels ;
- tests de stabilité et de performances sur PC.

### Phase C — Extension du contenu
- davantage de localités et activités ;
- circulation et population ;
- véhicules maritimes et aériens ;
- immobilier avancé, construction et propriétés spéciales ;
- météo, saisons et événements ;
- extension du catalogue de personnages, vêtements et options de personnalisation.

### Phase D — Portages
- adaptation Android et iOS ;
- optimisation et contrôles tactiles ;
- évaluation des versions consoles, accès développeur et certification.

## 13. Méthode de validation
Une fonctionnalité est considérée comme terminée uniquement si :
1. le code compile sans erreur ;
2. elle est intégrée dans une scène Unity ;
3. elle a été testée en conditions de jeu ;
4. les bugs bloquants sont corrigés ;
5. les changements sont versionnés dans Git.

## 14. Hors périmètre de la première bêta
Sauf décision ultérieure : multijoueur en ligne complet, totalité des véhicules prévus, totalité des bâtiments intérieurs, simulation économique exhaustive et portages consoles certifiés.

## 15. Points à préciser
- classification d'âge et contenu du jeu ;
- modèle de distribution et éventuelle monétisation ;
- mode solo uniquement ou multijoueur à terme ;
- niveau de réalisme des dégâts et de la conduite ;
- langues disponibles au lancement ;
- configuration minimale PC et appareils mobiles cibles ;
- modalités de sauvegarde et éventuelle synchronisation multiplateforme.

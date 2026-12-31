# FOB RIVIERA — Cahier des charges général
Version 0.1 — 31 décembre 2026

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
- Déplacement à pied : marche, course, saut et collisions.
- Caméra troisième personne configurable.
- Interactions contextuelles.
- Animations : locomotion, arrêt, saut, interaction et transitions.
- Personnalisation du personnage : apparence, vêtements et accessoires.
- Commandes clavier/souris, manette et commandes tactiles.
- Interface et commandes adaptées à la taille de l'écran.

Critères de validation : pas de traversée du sol, caméra stable, commandes cohérentes et performances acceptables.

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
- interface tactile spécifique au mobile.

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
- météo, saisons et événements.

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

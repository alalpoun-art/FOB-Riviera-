# FOB RIVIERA — Suite du développement

## Objectif
Construire une première bêta PC jouable, en conservant une base Unity extensible vers Android, iOS et les consoles. Cette feuille de route ne remplace pas les tests dans Unity : chaque étape doit être compilée et validée dans l'éditeur.

## Ordre de travail

### Étape 1 — Stabiliser le personnage
- Corriger et valider le placement au-dessus du terrain.
- Vérifier marche, course, saut, gravité et collisions.
- Vérifier le suivi caméra et le verrouillage de la souris.
- Remplacer la capsule de test par un modèle de personnage quand le contrôleur est stable.

**Critère de validation :** déplacement fiable sur une zone terrestre, sans traverser le sol ni tomber hors de la carte.

### Étape 2 — Première boucle de jeu
- Ajouter un point de départ clairement identifié.
- Ajouter une interaction simple (touche E) avec un objet de test.
- Afficher une indication d'interaction à l'écran.
- Préparer une structure réutilisable pour les futures missions et commerces.

**Critère de validation :** le joueur peut se déplacer, approcher un objet et déclencher une interaction.

### Étape 3 — Premier véhicule
- Intégrer un véhicule terrestre de test.
- Entrer et sortir du véhicule.
- Contrôler le véhicule au clavier et à la manette.
- Tester collisions, caméra et stabilité sur le terrain.

**Critère de validation :** conduire un véhicule dans une zone de test sans bug bloquant.

### Étape 4 — Économie et propriétés (prototype)
- Définir une monnaie de jeu et un portefeuille.
- Créer une parcelle achetable de test avec prix et propriétaire.
- Ajouter une interface d'achat simple.
- Préparer ensuite location, revente, banques et commerces.

**Critère de validation :** acheter une parcelle de test et voir son statut changer.

### Étape 5 — Préparation multiplateforme
- Centraliser les actions du joueur dans une couche d'input indépendante du matériel.
- Prévoir profils clavier/souris, manette et tactile.
- Ajouter des réglages qualité adaptés aux appareils.
- Tester d'abord PC, puis Android/iOS; préparer les exigences console séparément.

## Règles de production
- Ne pas régénérer le monde pour une modification du joueur, de l'interface ou des véhicules.
- Ne pas annoncer une fonctionnalité comme terminée avant compilation et test dans Unity.
- Faire des changements petits et vérifiables, avec un commit GitHub par étape cohérente.
- Préserver les systèmes et données de génération du monde existants.

# Feuille de route — FOB RIVIERA

Cette feuille de route décrit les étapes visées. Une étape n’est considérée comme terminée qu’après intégration et vérification dans Unity.

## Phase 0 — Fondations
- [x] Créer le dépôt GitHub public.
- [x] Ajouter le fichier `.gitignore` Unity.
- [ ] Stabiliser la structure du projet Unity 6.7 LTS / URP.
- [ ] Ajouter la configuration centrale du monde.
- [ ] Définir les conventions de coordonnées, d’unités et de nommage.
- [ ] Mettre en place une scène de test minimale.

## Phase 1 — Monde et terrain
- [ ] Valider les données d’altitude et leur orientation.
- [ ] Construire une zone de test réduite avant le monde complet.
- [ ] Vérifier les raccords entre tuiles, les hauteurs min/max et l’échelle verticale.
- [ ] Définir le découpage en secteurs et le chargement à la demande.
- [ ] Ajouter les matériaux de terrain, routes, eau et végétation.
- [ ] Mesurer les performances et la mémoire.

## Phase 2 — Joueur et caméra
- [ ] Contrôleur à la première personne.
- [ ] Contrôleur à la troisième personne.
- [ ] Interactions, inventaire et sauvegarde.
- [ ] Interface utilisateur de base.

## Phase 3 — Véhicules et déplacements
- [ ] Architecture commune des véhicules.
- [ ] Conduite, physique, entrée/sortie et caméra.
- [ ] Types de véhicules terrestres, nautiques et aériens.
- [ ] Circulation et navigation des véhicules IA.

## Phase 4 — Population et services
- [ ] Piétons et comportements de foule.
- [ ] Police et services d’urgence.
- [ ] Systèmes de circulation et de signalisation.
- [ ] Horaires et routines de population.

## Phase 5 — Économie et activités
- [ ] Argent, comptes et transactions.
- [ ] Propriétés et logements.
- [ ] Entreprises, emplois et gestion.
- [ ] Construction, agriculture et activités locales.

## Phase 6 — Région vivante
- [ ] Météo et saisons.
- [ ] Tourisme, loisirs et transports.
- [ ] Relations sociales et familiales.
- [ ] Sites patrimoniaux, domaines et îles privées.

## Phase 7 — Multijoueur
- [ ] Étude réseau et autorité serveur.
- [ ] Synchronisation des joueurs et des véhicules.
- [ ] Persistance et sécurité des données.
- [ ] Tests de charge.

## Règles de production
1. Construire et tester une petite zone avant de produire 150 × 150 km.
2. Ne pas déclarer une fonctionnalité terminée sans test reproductible.
3. Mesurer les performances sur la configuration matérielle cible.
4. Garder les systèmes indépendants et documentés.
5. Éviter de charger toute la région et toute la population simultanément.

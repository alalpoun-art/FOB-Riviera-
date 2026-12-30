# FOB RIVIERA

**FOB RIVIERA** est un projet de jeu en monde ouvert situé dans une région fictive inspirée de la Côte d’Azur.

> Projet en développement — les systèmes décrits dans la feuille de route sont des objectifs, pas des fonctionnalités déjà implémentées.

## Direction du projet

- Moteur : **Unity 6.7 LTS** (version de référence : `6000.2.11f1`)
- Pipeline graphique : **Universal Render Pipeline (URP)**
- Plateforme initiale : PC Windows
- Monde cible : **150 × 150 km** (objectif de conception)

## Vision

Créer une région ouverte comprenant littoral, reliefs, vallées, villes, villages, routes, ports et aéroport. Le jeu vise une simulation riche : véhicules, circulation, piétons, police, activités économiques, propriétés, métiers, services publics, tourisme, météo et saisons. Le multijoueur est envisagé dans une phase ultérieure.

## État actuel

Le dépôt contient les premières fondations de code et de documentation. Il ne contient pas encore un jeu jouable complet. Les dimensions du monde et les systèmes listés ci-dessus sont des objectifs de production.

## Démarrage

1. Installer Unity Hub et Unity 6.7 LTS.
2. Créer un projet **Universal 3D** nommé `FOB_RIVIERA`.
3. Récupérer le dossier `Assets/FOB_Riviera` de ce dépôt dans le projet.
4. Consulter [la feuille de route](Docs/ROADMAP.md) et [l’aperçu technique](Docs/TECHNICAL_OVERVIEW.md).

## Organisation

```text
Assets/
  FOB_Riviera/
    Scripts/
      Runtime/
        Core/
Docs/
```

## Configuration matérielle

La machine de développement annoncée dispose de 8 Go de RAM. Le projet doit donc être construit progressivement et profilé : scènes réduites, imports maîtrisés, streaming par secteurs, LOD et distances d’affichage adaptées. Une carte graphique performante ne compense pas une mémoire système insuffisante.

## Règle de validation

Toute fonctionnalité doit être testée dans Unity avant d’être marquée comme terminée. Le terrain et ses raccords doivent notamment être vérifiés dans une scène de test avant toute extension à l’échelle de la région.

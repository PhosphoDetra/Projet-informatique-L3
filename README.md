# Doodle Jump IA

Projet universitaire consistant à recréer un jeu de type Doodle Jump sous Unity et à entraîner des intelligences artificielles capables de monter le plus haut possible tout en gérant les obstacles et les ennemis.

## Fonctionnalités du jeu
- **Génération procédurale** : plateformes classiques, mobiles (bleues), cassables (marrons) et éphémères (blanches) avec difficulté progressive selon le score.
- **Éléments de gameplay** : traversée des bords de l'écran, bonus Jetpack, ennemis (Aliens) et canon orientable pour tirer.
- **Multi-environnements** : exécution de 80 zones de jeu en parallèle dans la même scène pour accélérer l'apprentissage.

## Approches IA implémentées
  **Apprentissage par renforcement (PPO)** : utilisation de Unity ML-Agents avec capteurs de distance (rayons) et Curriculum Learning (introduction progressive des Aliens).

## Prérequis
- **Unity** (projet 2D)
- **Python 3.10+** avec `mlagents` (version 0.30.0) et `numpy`
  (Aucun en soit si run directement via le build)

## Lancement rapide

### Mode entraînement (ML-Agents)
1. Lancer l'entraînement dans un terminal :
   ```bash
   mlagents-learn config/doodle.yaml --run-id=DoodleJump_Run

## Pour run le build, intallez le simplement et l'executer

# Royaume Stellaire

Tower Defense en C# et Avalonia UI - Projet de programmation orientée objet, BA3, ECAM Brussels Engineering School.

## Rapport du projet

[Consulter le rapport complet et les diagrammes UML](RAPPORT.md)

## Aperçu du jeu

![Royaume Stellaire en cours de partie](Assets/screenshot.png)

## Lancer le jeu

Prérequis : SDK .NET 10. Depuis le dossier contenant `TowerDefense.csproj` :

```powershell
dotnet restore
dotnet run --project TowerDefense.csproj
```

La première restauration nécessite une connexion Internet pour télécharger les dépendances NuGet. Aucun compte en ligne n'est nécessaire pour jouer. Ne pas décompresser une seconde copie des sources à l'intérieur du projet.

## Jouer

1. Sélectionner une case verte, choisir un type de tour puis cliquer sur Construire. On dispose de 150 pièces d'or et de 20 PV au départ.
2. Cliquer sur Lancer les vagues. Les ennemis suivent le chemin de `x(t)` vers `y(t)` et les tours attaquent automatiquement.
3. Sélectionner une tour pour l'améliorer (jusqu'au niveau 3), la revendre (70 % de l'investissement) ou changer son ciblage.
4. Utiliser Pluie d'étoiles pendant la partie : 40 dégâts avant résistance sur les ennemis présents, avec une recharge de 20 secondes.
5. Survivre aux cinq vagues pour gagner. Si la base atteint 0 PV, la partie est perdue. Nouvelle partie réinitialise le jeu mais conserve les scores.

| Tour                | Prix | Comportement                 |
| ------------------- | ---: | ---------------------------- |
| Royale (R)          |   50 | Dégâts directs sur une cible |
| Magie Stellaire (S) |   80 | Dégâts de zone               |
| Givre Enchanté (G)  |   65 | Dégâts et ralentissement     |

Trois types d'ennemis : sbire (rose), éclaireur (or), colosse (violet). Les stratégies disponibles sont Plus avancé, Plus proche et Plus faible. Chaque élimination rapporte de l'or et 100 points de score. Les cinq meilleurs scores des parties terminées sont stockés sous `%LOCALAPPDATA%\RoyaumeStellaire\scores.txt` sur Windows.

## Configuration

- `Data/map.txt` : une carte rectangulaire, avec `.` pour un terrain constructible, `P` pour le chemin, `S` pour le départ et `B` pour la base. Le chemin doit être unique, continu, sans embranchement et formé de cases adjacentes horizontalement ou verticalement.
- `Data/waves.txt` : une ligne par vague, au format `Type,Nombre,IntervalleEnMillisecondes`. Les types disponibles sont `Normal`, `Fast` et `Tank`.

Les fichiers sont copiés dans le dossier d'exécution par la compilation.

## Organisation

- `Models` : règles, état du jeu et entités, sans dépendance à Avalonia.
- `Factories` : création des types de tours et d'ennemis à partir de leur nom.
- `Strategies` : stratégies de ciblage interchangeables.
- `ViewModels` : commandes, notifications et boucle de jeu avec `DispatcherTimer`.
- `Views` : interface XAML.
- `Services` : sauvegarde des scores.
- `Tests` : vérifications console du moteur, indépendantes d'Avalonia.

Les patterns principaux sont Factory (création extensible par enregistrement) et Strategy (choix de cible interchangeable). Les règles du moteur ne doivent pas être modifiées pour ajouter un type de tour ou d'ennemi : créer une classe dérivée et l'enregistrer dans la Factory lors de l'initialisation. Une apparence spécifique peut être ajoutée dans le ViewModel ; une couleur par défaut est déjà prévue. Le code suit une architecture MVVM simple.

## Tests du moteur

```powershell
dotnet run --project Tests/Tests.csproj
```

Les tests ne nécessitent ni Avalonia ni bibliothèque de test supplémentaire. Ils vérifient notamment les données, l'économie, les stratégies, les attaques, le sort, la victoire, la défaite et la sauvegarde. Ils utilisent un fichier temporaire pour ne pas écraser les scores du joueur.

Pour la validation graphique, jouer une partie, tester chaque tour, changer le ciblage en cours de jeu, terminer une partie, relancer et vérifier les scores. La suite console ne remplace pas ces vérifications manuelles.

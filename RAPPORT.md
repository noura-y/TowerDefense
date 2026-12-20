# Royaume Stellaire

**Projet Tower Defense 2026 de programmation orientée objet**  
ECAM Brussels Engineering School, BA3, année académique 2026-2027  
Enseignant : Quentin Lurkin  
Autrice : Noura Yassini El Bahoudi

## Table des matières

1. [Introduction](#1-introduction)
2. [Fonctionnalité supplémentaire : Pluie d'étoiles](#2-fonctionnalité-supplémentaire--pluie-détoiles)
3. [Architecture et diagrammes de classes](#3-architecture-et-diagramme-de-classes)
4. [Diagramme de séquence](#4-diagramme-de-séquence--construction-dune-tour)
5. [Diagramme d'activité](#5-diagramme-dactivité--boucle-de-jeu)
6. [Design Patterns utilisés](#6-design-patterns-utilisés)
7. [Principes SOLID](#7-principes-solid)
8. [Démonstration de l'extensibilité](#8-démonstration-de-lextensibilité)
9. [Validation et limites](#9-validation-et-limites)
10. [Conclusion](#10-conclusion)

## 1. Introduction

Le projet consiste à réaliser un Tower Defense en C# avec Avalonia UI. Dans Royaume Stellaire, le joueur défend une base contre des vagues d'ennemis qui suivent un chemin défini sur une carte. Il dispose initialement de 150 pièces d'or et de 20 points de vie. Il doit utiliser ses ressources pour construire, améliorer et revendre des tours, puis adapter leur stratégie de ciblage pendant la partie.

L'objectif technique est de séparer les règles du jeu de l'affichage et de faciliter l'ajout de nouveaux comportements. Le thème royal et magique distingue les trois familles de tours : la Tour Royale inflige des dégâts directs, la Magie Stellaire des dégâts de zone et le Givre Enchanté ralentit les ennemis. Les trois types d'ennemis possèdent des vitesses, des résistances et des points de vie différents.

| Tour           | Prix | Comportement                |
| -------------- | ---: | --------------------------- |
| `RoyalTower`   |   50 | Attaque sur une seule cible |
| `StellarTower` |   80 | Attaque de zone             |
| `FrostTower`   |   65 | Attaque et ralentissement   |

| Ennemi        |  PV | Vitesse (cases/s) | Résistance | Dégâts à la base | Récompense en or |
| ------------- | --: | ----------------: | ---------: | ---------------: | ---------------: |
| `NormalEnemy` |  60 |                 1 |        0 % |                1 |               12 |
| `FastEnemy`   |  35 |                 2 |       10 % |                1 |               15 |
| `TankEnemy`   | 150 |               0,6 |       40 % |                3 |               30 |

Les tours peuvent être améliorées jusqu'au niveau 3. La revente rembourse 70 % du prix d'achat et des améliorations, arrondis à l'entier inférieur. Chaque élimination rapporte 100 points de score, en plus de la récompense en or. Les cinq meilleurs scores sont conservés dans un fichier local.

## 2. Fonctionnalité supplémentaire : Pluie d'étoiles

Pluie d'étoiles est un sort que le joueur peut déclencher pour infliger 40 dégâts de base à chaque ennemi vivant présent sur la carte. La résistance de chaque ennemi est prise en compte par sa méthode `TakeDamage`. Par exemple, un colosse ayant une résistance de 40 % reçoit 24 dégâts effectifs.

Pour maintenir l'équilibre du jeu, le sort est soumis à un temps de recharge de 20 secondes. Il est disponible uniquement pendant une partie en cours, si au moins un ennemi vivant est présent et si la recharge est terminée. Le bouton de l'interface est activé ou désactivé grâce à `SpellCommand`, dont la condition d'exécution utilise `Engine.CanCastSpell`.

La méthode `GameEngine.CastSpell()` applique les dégâts et initialise `SpellCooldown`. La boucle de jeu diminue ensuite cette valeur en fonction du temps écoulé. Les ennemis éliminés sont traités par la même logique que ceux éliminés par les tours : ils disparaissent et rapportent de l'or et des points. Le comportement est donc dans le modèle, tandis que le ViewModel transmet la commande et actualise l'affichage.

Fichiers concernés : [GameEngine.cs](Models/GameEngine.cs), [Enemy.cs](Models/Enemy.cs), [MainWindowViewModel.cs](ViewModels/MainWindowViewModel.cs) et [MainWindow.axaml](Views/MainWindow.axaml).

## 3. Architecture et diagramme de classes

### 3.1. Organisation MVVM

L'organisation s'appuie sur le pattern Model-View-ViewModel vu au cours 7. Le modèle contient l'état et les règles de la partie, le ViewModel expose cet état et les commandes nécessaires à l'interface, et la vue affiche les données à l'aide des liaisons XAML (bindings).

| Partie                  | Responsabilité                                                                   | Exemples                                                 |
| ----------------------- | -------------------------------------------------------------------------------- | -------------------------------------------------------- |
| Model                   | Gérer les règles et l'état de la partie                                          | `GameEngine`, `GameMap`, `Enemy`, `Tower`                |
| ViewModel               | Adapter l'état du modèle aux besoins de l'interface et transmettre les commandes | `MainWindowViewModel`, `TileViewModel`, `EnemyViewModel` |
| View                    | Définir la présentation et les contrôles                                         | `MainWindow.axaml`                                       |
| Services                | Lire et sauvegarder les scores                                                   | `ScoreStore`                                             |
| Factories et Strategies | Créer les entités et sélectionner les cibles                                     | `TowerFactory`, `EnemyFactory`, `ITargetingStrategy`     |

`GameEngine` ne référence aucune classe Avalonia. Le temps écoulé est transmis à sa méthode `Update(double deltaTime)`. Le `DispatcherTimer` du ViewModel déclenche les mises à jour environ 60 fois par seconde, et un `Stopwatch` mesure le temps écoulé entre deux mises à jour, limité à 0,1 seconde pour éviter un saut trop important après une interruption. Cette séparation permet d'exécuter les tests du moteur sans ouvrir l'interface graphique.

### 3.2. Diagramme de classes du modèle

Le diagramme est limité aux attributs, méthodes et relations essentiels pour conserver une bonne lisibilité. Les propriétés C# sont représentées comme des attributs UML. Les classes et les interfaces correspondent au code existant.

```mermaid
classDiagram
    direction TB
    class GameEngine {
        -_waveIndex : int
        -_remainingToSpawn : int
        -_spawnDelay : double
        +BaseHealth : int
        +Gold : int
        +Score : int
        +SpellCooldown : double
        +State : GameState
        +Start()
        +Update(deltaTime : double)
        +Build(cell, type, strategy) string
        +Upgrade(cell) string
        +Sell(cell) string
        +SetStrategy(cell, strategy) string
        +CastSpell()
        +Reset()
    }
    class GameState {
        <<enumeration>>
        Ready
        Running
        Won
        Lost
    }
    class GameMap {
        +Rows : int
        +Columns : int
        +GameMap(filename : string)
        -BuildPath(cells)
    }
    class MapCell {
        +Row : int
        +Column : int
        +Symbol : char
        +IsBuildable : bool
    }
    class WaveDefinition {
        +EnemyType : string
        +Count : int
        +Interval : double
        +Load(filename : string)$
    }
    class Enemy {
        <<abstract>>
        +Health : double
        +MaxHealth : double
        +Speed : double
        +Resistance : double
        +Progress : double
        +IsDead : bool
        +TakeDamage(damage : double)
        +Slow(factor, duration)
        +Move(deltaTime, path) bool
    }
    class NormalEnemy
    class FastEnemy
    class TankEnemy
    class Tower {
        <<abstract>>
        +Name : string
        +Cost : int
        +Level : int
        +Range : double
        +Damage : double
        +SellValue : int
        +Update(deltaTime, enemies)
        +ChangeStrategy(strategy)
        +DistanceTo(enemy) double
        #Attack(target, enemies)*
    }
    class RoyalTower
    class StellarTower
    class FrostTower
    class ITargetingStrategy {
        <<interface>>
        +Name : string
        +Select(tower, enemies) Enemy
    }
    class FirstStrategy
    class NearestStrategy
    class WeakestStrategy
    class EnemyFactory {
        +Register(name, creator)
        +Supports(name) bool
        +Create(name) Enemy
    }
    class TowerFactory {
        +Register(name, creator)
        +Create(name, cell) Tower
    }

    GameEngine --> GameState : état
    GameEngine --> "1" GameMap : utilise
    GameMap "1" *-- "1..*" MapCell : contient
    GameEngine --> "1..*" WaveDefinition : vagues
    GameEngine --> "0..*" Enemy : actifs
    GameEngine --> "0..*" Tower : construites
    GameEngine --> "1" EnemyFactory
    GameEngine --> "1" TowerFactory
    Tower --> "1" MapCell : position
    Enemy <|-- NormalEnemy
    Enemy <|-- FastEnemy
    Enemy <|-- TankEnemy
    Tower <|-- RoyalTower
    Tower <|-- StellarTower
    Tower <|-- FrostTower
    Tower --> "1" ITargetingStrategy : ciblage
    ITargetingStrategy <|.. FirstStrategy
    ITargetingStrategy <|.. NearestStrategy
    ITargetingStrategy <|.. WeakestStrategy
    EnemyFactory ..> Enemy : crée
    TowerFactory ..> Tower : crée
    Tower ..> Enemy : attaque
```

La carte est composée de cases créées lors du chargement. Le chemin est une liste ordonnée de références vers certaines de ces mêmes cases, et non une deuxième copie des cases. Une tour référence sa case, mais ne la possède pas : elle peut être revendue sans supprimer la case. Le moteur conserve des collections de tours et d'ennemis actifs. Il accepte leurs classes de base `Tower` et `Enemy` plutôt que de dépendre d'un type concret.

`Tower` et `Enemy` sont des classes abstraites, car elles rassemblent les propriétés et comportements communs aux entités. Leurs classes dérivées définissent les caractéristiques spécifiques. Le choix du ciblage est une relation d'association avec l'interface `ITargetingStrategy`, car il doit pouvoir être remplacé pendant la partie. Les Factory créent les entités sans imposer leur type concret au moteur.

### 3.3. Diagramme de classes complémentaire de l'interface

```mermaid
classDiagram
    direction TB
    class MainWindow
    class ObservableObject
    class ViewModelBase {
        <<abstract>>
    }
    class MainWindowViewModel {
        +Status : string
        +Message : string
        +SelectedType : string
        +SelectedStrategy : string
        +BuildCommand : RelayCommand
        +StartCommand : RelayCommand
        +SpellCommand : RelayCommand
        -SelectCell(cell)
        -Act(action)
        -RefreshSelection()
        -Tick()
        -SaveScore()
    }
    class TileViewModel {
        +X : double
        +Y : double
        +Label : string
        +SelectCommand : RelayCommand
        +Refresh(selected : bool)
    }
    class EnemyViewModel {
        +X : double
        +Y : double
        +HealthWidth : double
        +Refresh(deltaTime : double)
    }
    class ScoreStore {
        -_filename : string
        +Load()
        +Save(score : int)
    }
    class DispatcherTimer
    class GameEngine
    class GameMap
    class MapCell
    class Enemy
    class TowerFactory
    class ITargetingStrategy {
        <<interface>>
    }
    ObservableObject <|-- ViewModelBase
    ViewModelBase <|-- MainWindowViewModel
    ViewModelBase <|-- TileViewModel
    ViewModelBase <|-- EnemyViewModel
    MainWindow --> "1" MainWindowViewModel : DataContext
    MainWindowViewModel --> "1" GameEngine
    MainWindowViewModel --> "1" GameMap
    MainWindowViewModel --> "1" DispatcherTimer
    MainWindowViewModel --> "1" ScoreStore
    MainWindowViewModel --> "1" TowerFactory
    MainWindowViewModel --> "1..*" ITargetingStrategy : choix
    MainWindowViewModel "1" *-- "1..*" TileViewModel : Tiles
    MainWindowViewModel "1" *-- "0..*" EnemyViewModel : Enemies
    TileViewModel --> "1" MapCell
    TileViewModel --> "1" GameEngine
    EnemyViewModel --> "1" Enemy
```

Le ViewModel principal crée un `TileViewModel` par case et un `EnemyViewModel` pour chaque ennemi affiché. Les propriétés de position sont calculées à partir des coordonnées du modèle. La vue ne contient ni règles d'économie ni calcul des attaques. Le `DataContext` de la fenêtre est initialisé dans `App.axaml.cs`.

Liens avec le cours : chapitres 1 (relations), 2 (encapsulation), 3 (héritage et polymorphisme), 4 (interfaces et classes abstraites), 6 (Avalonia UI), 7 (MVVM) et 9 (UML).

## 4. Diagramme de séquence : construction d'une tour

Ce scénario commence après la sélection d'une case, d'un type de tour et d'une stratégie de ciblage. Le joueur clique sur Construire. La commande `BuildCommand` appelle `Act`, qui délègue au moteur la construction. Le moteur vérifie l'état de la partie, la case et son occupation, demande à la Factory de créer la tour, vérifie le budget puis effectue l'achat si les conditions sont remplies.

```mermaid
sequenceDiagram
    actor J as Joueur
    participant V as MainWindow
    participant VM as MainWindowViewModel
    participant E as GameEngine
    participant F as TowerFactory
    participant T as Tower

    J->>V: Cliquer sur Construire
    V->>VM: BuildCommand.Execute()
    VM->>VM: Act(action)
    alt Aucune case sélectionnée
        VM->>VM: Message = Sélectionne une case
    else Case sélectionnée
        VM->>E: Build(cell, type, strategy)
        E->>E: Vérifier état, terrain et occupation
        alt Construction interdite
            E-->>VM: Message de refus
        else Case valide et libre
            E->>F: Create(type, cell)
            F->>T: Construire le type enregistré
            F-->>E: Référence de la tour
            alt Or insuffisant
                E-->>VM: Or insuffisant
            else Budget suffisant
                E->>T: ChangeStrategy(strategy)
                E->>E: Déduire Cost et ajouter la tour
                E-->>VM: Tour construite
            end
        end
        VM->>VM: Affecter Message et RefreshSelection()
        VM->>VM: OnPropertyChanged(Status)
    end
    VM-->>V: Notifications de propriétés (bindings)
    V-->>J: Afficher le résultat
```

La tour créée par la Factory n'est ajoutée à la partie que lorsque le joueur possède suffisamment d'or. Pour un achat refusé, l'or et le nombre de tours restent inchangés. Le ViewModel ne doit pas décider si une tour est constructible : cette responsabilité appartient au moteur. Le diagramme simplifie l'affichage des détails de sélection, notamment le calcul du prix affiché par `BuildInfo`.

## 5. Diagramme d'activité : boucle de jeu

Le diagramme montre le comportement d'une partie après l'activation du bouton Lancer les vagues. Chaque passage dans la boucle correspond à un appel de `GameEngine.Update(deltaTime)` effectué par le ViewModel.

```mermaid
flowchart TD
    A((Début)):::initial --> B[Passer à l'état Running et démarrer le timer]
    B --> C[Mesurer le temps écoulé]
    C --> D[Diminuer le temps de recharge du sort]
    D --> E[Mettre à jour le délai d'apparition]
    E --> F{Ennemi à faire apparaître et délai écoulé ?}
    F -->|Oui| G[Créer un ennemi avec EnemyFactory et l'ajouter]
    G --> F
    F -->|Non| H[Mettre à jour les tours et lancer les attaques possibles]
    H --> V{Au moins un ennemi actif ?}
    V -->|Oui| I[Examiner le prochain ennemi actif]
    V -->|Non| P{PV de la base = 0 ?}
    I --> J{Ennemi mort ?}
    J -->|Oui| K[Ajouter or et score, retirer l'ennemi]
    J -->|Non| L[Déplacer l'ennemi]
    L --> M{Base atteinte ?}
    M -->|Oui| N[Retirer des PV à la base et retirer l'ennemi]
    M -->|Non| O{Autre ennemi à examiner ?}
    K --> O
    N --> O
    O -->|Oui| I
    O -->|Non| P
    P -->|Oui| Q[État Lost]
    P -->|Non| R{Vague terminée ?}
    R -->|Non| U[Actualiser l'affichage]
    R -->|Oui| S{Dernière vague ?}
    S -->|Non| T[Préparer la vague suivante et régler le délai à 2 s]
    T --> U
    S -->|Oui| W[État Won]
    U --> C
    Q --> X[Actualiser l'affichage et arrêter le timer]
    W --> X
    X --> Y[Sauvegarder le score et retirer les ennemis affichés]
    Y --> Z(((Fin))):::final
    classDef initial fill:#222,stroke:#222,color:#fff;
    classDef final fill:#222,stroke:#222,color:#fff;
```

Si la liste d'ennemis actifs est vide, la phase d'examen des ennemis est ignorée. La vague est terminée uniquement lorsque tous ses ennemis ont été générés et qu'il ne reste plus d'ennemi actif. Les ennemis arrivés à la base sont retirés après avoir infligé leurs dégâts. La défaite est prioritaire lorsque les PV de la base deviennent nuls. Sinon, le moteur passe à la vague suivante ou déclare la victoire après la dernière vague. Les actions du joueur, par exemple la construction ou l'utilisation du sort, sont traitées par les commandes du ViewModel entre les mises à jour.

## 6. Design Patterns utilisés

Les trois patterns suivants correspondent aux notions du cours 10. Les deux premiers concernent directement la structure et les comportements du moteur.

### 6.1. Factory (pattern de création)

**Problème :** la classe `GameEngine` doit pouvoir créer différents types de tours et d'ennemis à partir d'un choix du joueur ou d'un nom dans un fichier. Si elle contenait une série de conditions associant chaque nom à une classe concrète, le moteur devrait être modifié lors de chaque ajout de type.

**Solution :** les classes `TowerFactory` et `EnemyFactory` centralisent la création à l'aide d'un dictionnaire associant un nom à une fonction de création. Les fonctions sont enregistrées au démarrage dans `MainWindowViewModel`.

Par exemple, la fonction de création de la Tour Royale est enregistrée ainsi :

```csharp
_towerFactory.Register("Tour Royale", cell => new RoyalTower(cell));
```

Le moteur utilise ensuite la méthode `Create(type, cell)` sans connaître la classe concrète de la tour. Le même principe est utilisé pour les ennemis. Un type supplémentaire nécessite un enregistrement et non une nouvelle condition dans le moteur.

Cette implémentation est une Factory par enregistrement, conformément au principe de délégation de la création présenté au cours 10. Elle n'est pas une hiérarchie complexe de fabriques.

### 6.2. Strategy (pattern comportemental)

**Problème :** une tour peut sélectionner une cible selon plusieurs critères, et le joueur doit pouvoir changer ce critère sans perdre la tour ou changer sa classe. Un héritage combinant chaque type de tour et chaque ciblage multiplierait inutilement les classes.

**Solution :** `ITargetingStrategy` définit une méthode `Select(Tower tower, IEnumerable<Enemy> enemies)`. Trois classes implémentent cette interface :

- `FirstStrategy` sélectionne l'ennemi ayant la plus grande progression sur le chemin.
- `NearestStrategy` sélectionne l'ennemi le plus proche de la tour.
- `WeakestStrategy` sélectionne l'ennemi ayant le moins de points de vie restants.

La méthode `Tower.Update` sélectionne d'abord les ennemis vivants situés dans la portée de la tour. Elle délègue ensuite le choix final à la stratégie :

```csharp
var candidates = enemies.Where(e => !e.IsDead && DistanceTo(e) <= Range);
Enemy? target = Strategy.Select(this, candidates);
```

Le moteur peut remplacer la stratégie de la tour en appelant `ChangeStrategy`. Le comportement de ciblage est donc interchangeable sans changer ni le type ni le niveau de la tour. Le pattern applique aussi la préférence pour la composition plutôt que la multiplication des relations d'héritage (cours 3 et 10).

### 6.3. Observer (notifications de l'interface)

**Problème :** les informations affichées (or, PV de la base, position des ennemis) évoluent pendant la partie. La vue doit être informée de ces changements sans que le moteur contrôle directement les composants graphiques.

**Solution :** `ViewModelBase` hérite de `ObservableObject` du CommunityToolkit.Mvvm. Les ViewModels utilisent `OnPropertyChanged` et `SetProperty` pour notifier les changements de propriétés. Les listes d'objets affichés reposent sur `ObservableCollection`, qui notifie également les ajouts et suppressions. Les bindings de la vue réagissent à ces notifications.

Ce mécanisme réutilise le principe Observer étudié aux cours 6 et 10. La bibliothèque fournit le mécanisme de notification ; le projet ne réimplémente pas une classe Observer spécifique.

## 7. Principes SOLID

### 7.1. Single Responsibility Principle (SRP)

Une classe devrait avoir une responsabilité principale et une raison principale de changer.

Dans le projet, `GameEngine` est responsable des règles du jeu alors que `ScoreStore` s'occupe exclusivement de la persistance des scores. Un changement de format de stockage, par exemple vers un fichier JSON, concerne principalement `ScoreStore` et non les méthodes d'attaque du moteur. De même, modifier la couleur des ennemis concerne `EnemyViewModel` ou la vue, et non les règles de déplacement de `Enemy`.

La séparation modèle/interface, étudiée aux cours 6 et 7, participe au respect du SRP. Une limite est que `GameEngine` rassemble plusieurs règles de la partie et que le ViewModel principal gère aussi l'initialisation et le timer. Pour la taille actuelle du projet, ces responsabilités restent cohérentes. Elles pourraient être décomposées si le jeu devenait plus complexe.

### 7.2. Open/Closed Principle (OCP)

Une classe doit pouvoir être étendue sans devoir modifier systématiquement son comportement existant.

`GameEngine.Update` utilise les collections d'objets de types `Tower` et `Enemy`. Lorsqu'il appelle `tower.Update` ou `enemy.Move`, il n'a pas besoin de connaître les classes concrètes. Une nouvelle tour peut hériter de `Tower` et redéfinir son attaque. Un nouveau ciblage peut implémenter `ITargetingStrategy` sans modifier les stratégies existantes ni l'algorithme d'attaque.

L'enregistrement des nouveaux types dans le ViewModel initial et, pour les ennemis, leur utilisation dans le fichier de vagues restent nécessaires. Le moteur et les classes existantes de tours ou d'ennemis n'ont en revanche pas besoin d'être modifiés. Cette application pratique de l'OCP correspond aux cours 4 et 8.

### 7.3. Interface Segregation Principle (ISP)

Une interface doit rester adaptée au rôle de ses utilisateurs et ne pas imposer de méthodes inutiles. `ITargetingStrategy` contient seulement le nom du ciblage et la méthode de sélection. Une stratégie n'a pas à gérer l'économie, la sauvegarde, le déplacement ou l'affichage. Chaque implémentation peut donc se concentrer sur son propre critère.

Le projet illustre aussi l'inversion de dépendance à cet endroit : `Tower` dépend de l'interface de ciblage et non exclusivement d'une stratégie concrète. Il existe toutefois des dépendances concrètes ailleurs, par exemple les Factory passées au moteur. Il ne s'agit pas de prétendre à une application parfaite de tous les principes SOLID.

## 8. Démonstration de l'extensibilité

### 8.1. Ajouter un nouveau type de tour

Prenons l'exemple d'une tour d'éclat. Elle attaquerait une cible avec des dégâts de 35, un prix de 100 pièces et une portée de quatre cases. L'exemple suivant est une extension possible, qui n'est pas incluse dans la version actuelle du jeu.

**Étape 1 :** créer `Models/RadiantTower.cs`.

```csharp
using System.Collections.Generic;

namespace TowerDefense.Models;

public class RadiantTower : Tower
{
    public RadiantTower(MapCell cell) : base(cell) { }

    public override string Name => "Tour Éclat";
    public override string Symbol => "E";
    public override int Cost => 100;
    public override double Range => 4;
    protected override double BaseDamage => 35;
    protected override double Cooldown => 1.2;

    protected override void Attack(Enemy target,
        IReadOnlyList<Enemy> enemies)
    {
        target.TakeDamage(Damage);
    }
}
```

Cette classe hérite des mécanismes existants de sélection de cible, de recharge, d'amélioration et de revente. Elle définit uniquement les propriétés et l'attaque spécifiques à ce type.

**Étape 2 :** enregistrer la tour dans le constructeur de `MainWindowViewModel`, à côté des trois autres enregistrements et avant l'initialisation des choix de tours :

```csharp
_towerFactory.Register("Tour Éclat", cell => new RadiantTower(cell));
```

La liste des types de tours est obtenue à partir de la Factory. Le nouveau type apparaîtrait donc dans la liste déroulante sans modification du XAML. `TileViewModel` prévoit déjà une couleur par défaut pour les types de tours non reconnus et affiche le symbole fourni par l'entité.

**Étape 3 :** compiler puis vérifier que le nouveau type apparaît, coûte 100 pièces, attaque dans sa portée et accepte les commandes d'amélioration, de revente et de changement de ciblage.

Ces étapes ne nécessitent aucune modification de `GameEngine`, de `Tower` ou des classes de tours déjà présentes. Il s'agit d'une démonstration de conception à partir du code actuel, pas d'un résultat de test de cette extension.

### 8.2. Autres possibilités d'extension

Un nouvel ennemi peut être ajouté en créant une classe dérivée de `Enemy`, en définissant ses propriétés et en l'enregistrant dans `EnemyFactory`. Son nom peut alors être utilisé dans `Data/waves.txt`. Une carte ou des vagues différentes peuvent être configurées via les fichiers de données existants, sans changer l'algorithme du moteur. Les cartes doivent conserver un chemin unique et continu et les fichiers doivent respecter leur format.

Un nouveau ciblage peut également être ajouté en implémentant `ITargetingStrategy` et en enregistrant l'instance dans la collection des stratégies initialisées par `MainWindowViewModel`.

## 9. Validation et limites

Les tests console du dossier [Tests](Tests) vérifient le modèle sans dépendance à Avalonia. Ils se lancent avec :

```powershell
dotnet run --project Tests/Tests.csproj
```

Les 17 vérifications couvrent notamment le chargement de la carte et des vagues, les opérations économiques, le changement de stratégie, les résistances, le ralentissement, les dégâts de zone, la recharge du sort, la victoire sur une vague de test courte, la défaite et la persistance des cinq meilleurs scores. La compilation et ces tests ont réussi lors du développement sur Windows.

Ces tests ne remplacent pas une partie complète avec l'interface graphique, ni une vérification de chaque cas limite. Le jeu reste volontairement simple : un chemin unique sans embranchement, des attaques sans simulation de projectiles et un stockage local des scores. L'équilibrage des cinq vagues peut être ajusté dans le fichier de configuration. L'extension Tour Éclat présentée dans le rapport n'a pas été intégrée ni exécutée dans le jeu livré.

## 10. Conclusion

Royaume Stellaire répond aux principales fonctionnalités du cahier des charges du Tower Defense. Le jeu possède une logique indépendante de l'interface graphique, plusieurs types de tours et d'ennemis, des stratégies interchangeables, des vagues paramétrables, une économie et une sauvegarde persistante des scores. Le sort Pluie d'étoiles ajoute une décision supplémentaire au joueur.

Les classes abstraites, les interfaces, le polymorphisme, les Factory et le pattern Strategy permettent de conserver une structure extensible sans multiplier les conditions dans le moteur. MVVM et les notifications Observer séparent la présentation des règles du jeu. L'intérêt du projet réside donc avant tout dans la conception orientée objet, la lisibilité et la possibilité de tester et de faire évoluer le modèle plutôt que dans la complexité graphique.

## Références

- Quentin Lurkin, _Projet 2026 - Tower Defense_, énoncé du cours PO3T.
- Quentin Lurkin, _Cours 1 : Rappels et relations_, _Cours 2 : Encapsulation et Immuabilité_, _Cours 3 : Héritage et polymorphisme_, _Cours 4 : Interface et classe abstraite_.
- Quentin Lurkin, _Cours 6 : Avalonia UI_, _Cours 7 : Avalonia UI - MVVM_, _Cours 8 : Principes SOLID_, _Cours 9 : Modélisation UML_, _Cours 10 : Design Patterns_.
- Code source du projet et [README](README.md).

## Utilisation de l'intelligence artificielle

ChatGPT (OpenAI) a été utilisé comme outil d'assistance
pour la génération et la correction de code C#, la résolution des erreurs, la rédaction et la mise en page du rapport et la corrections/mise en page des diagrammes UML.

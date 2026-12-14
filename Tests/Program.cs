using System;
using System.IO;
using System.Linq;
using TowerDefense.Models;
using TowerDefense.Factories;
using TowerDefense.Strategies;
using TowerDefense.Services;

// Tests simples en console, sans interface graphique ni bibliothèque de tests.
static void Check(bool condition, string name)
{
    if (!condition) throw new Exception("Échec : " + name);
    Console.WriteLine("OK : " + name);
}

string data = Path.Combine(AppContext.BaseDirectory, "Data");
GameMap map = new GameMap(Path.Combine(data, "map.txt"));
var waves = WaveDefinition.Load(Path.Combine(data, "waves.txt"));
Check(map.Cells.Count == map.Rows * map.Columns && map.Path[0].Symbol == 'S' &&
      map.Path[^1].Symbol == 'B' && waves.Count == 5, "Carte et configuration des vagues");

EnemyFactory enemies = new();
enemies.Register("Normal", () => new NormalEnemy());
enemies.Register("Fast", () => new FastEnemy());
enemies.Register("Tank", () => new TankEnemy());
TowerFactory towers = new();
towers.Register("Royale", c => new RoyalTower(c));
towers.Register("Stellaire", c => new StellarTower(c));
towers.Register("Givre", c => new FrostTower(c));
FirstStrategy first = new();
MapCell cell = map.Cells.First(c => c.Row == 0 && c.Column == 1);
GameEngine engine = new(map, enemies, towers, waves);
engine.Build(map.Path[0], "Royale", first);
Check(engine.Gold == 150 && engine.Towers.Count == 0, "Construction interdite sur le chemin");
engine.Build(cell, "Royale", first);
Check(engine.Gold == 100 && engine.Towers.Count == 1, "Construction et coût");
engine.Build(cell, "Royale", first);
Check(engine.Gold == 100 && engine.Towers.Count == 1, "Case occupée");
engine.Upgrade(cell);
Check(engine.Gold == 75 && engine.TowerAt(cell)?.Level == 2, "Amélioration");
engine.SetStrategy(cell, new WeakestStrategy());
Check(engine.TowerAt(cell)?.Strategy is WeakestStrategy, "Changement de ciblage");
engine.Sell(cell);
Check(engine.Gold == 127 && engine.Towers.Count == 0, "Revente à 70 %");
engine.Reset();
Check(engine.Gold == 150 && engine.BaseHealth == 20 && engine.Score == 0, "Réinitialisation");

Enemy tank = new TankEnemy();
tank.TakeDamage(40);
Check(Math.Abs(tank.Health - 126) < 0.001, "Résistance du colosse");
Enemy fast = new FastEnemy();
fast.Slow(0.5, 1.5);
fast.Move(1, map.Path);
Check(Math.Abs(fast.Progress - 1) < 0.001 && fast.IsSlowed, "Ralentissement");
fast.Move(1, map.Path);
Check(Math.Abs(fast.Progress - 2.5) < 0.001 && !fast.IsSlowed, "Fin du ralentissement");

Enemy a = new NormalEnemy();
Enemy b = new NormalEnemy();
a.Move(0, map.Path);
b.Move(0.5, map.Path);
new StellarTower(cell).Update(0, new[] { a, b });
Check(a.Health == 28 && b.Health == 28, "Dégâts de zone");
Enemy c = new NormalEnemy();
c.Move(0, map.Path);
new FrostTower(cell).Update(0, new[] { c });
Check(c.Health == 50 && c.IsSlowed, "Attaque de givre");

// Une vague courte permet de tester une victoire de façon reproductible.
GameEngine win = new(map, enemies, towers, new[] { new WaveDefinition("Normal", 1, 1) });
win.Build(cell, "Royale", first);
win.Start();
for (int i = 0; i < 1000 && win.State == GameState.Running; i++) win.Update(0.05);
Check(win.State == GameState.Won && win.Score == 100 && win.Gold == 112,
      "Victoire, élimination, score et récompense");

GameEngine spell = new(map, enemies, towers, new[] { new WaveDefinition("Normal", 1, 1) });
spell.Start();
spell.Update(0.05);
spell.CastSpell();
Check(spell.Enemies[0].Health == 20 && spell.SpellCooldown == 20 && !spell.CanCastSpell,
      "Sort et recharge");

engine.Start();
for (int i = 0; i < 20000 && engine.State == GameState.Running; i++) engine.Update(0.05);
Check(engine.State == GameState.Lost && engine.BaseHealth == 0, "Défaite sans défense");

// Utilise un fichier temporaire pour ne pas modifier les scores du joueur.
string folder = Path.Combine(Path.GetTempPath(), "RoyaumeStellaire-test-" + Guid.NewGuid());
try
{
    string filename = Path.Combine(folder, "scores.txt");
    ScoreStore scores = new(filename);
    foreach (int score in new[] { 100, 800, 200, 500, 300, 400 }) scores.Save(score);
    Check(new ScoreStore(filename).Load().SequenceEqual(new[] { 800, 500, 400, 300, 200 }),
          "Persistance des cinq meilleurs scores");
}
finally
{
    if (Directory.Exists(folder)) Directory.Delete(folder, true);
}
Console.WriteLine("Tous les tests du moteur ont réussi.");

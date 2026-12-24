// Some Other Tale - A computer RPG
// Written in 2026 by Dana Larose <ywg.dana@gmail.com>
//
// To the extent possible under law, the author(s) have dedicated all copyright
// and related and neighboring rights to this software to the public domain
// worldwide. This software is distributed without any warranty.
//
// You should have received a copy of the CC0 Public Domain Dedication along 
// with this software. If not, 
// see <http://creativecommons.org/publicdomain/zero/1.0/>.

namespace BardsTaleKnockOff;

[Flags]
enum MonsterFlag
{
  None            = 0b0000000000000000,
  Undead          = 0b0000000000000001,
  Ranged          = 0b0000000000000010,
  Poison          = 0b0000000000000100,
  Corrosion       = 0b0000000000001000,
  Wither          = 0b0000000000010000,
  Dragon          = 0b0000000000100000,
  Possession      = 0b0000000001000000,
  Illusion        = 0b0000000010000000,
  Demon           = 0b0000000100000000,
  Temporary       = 0b0000001000000000
}

enum MonsterScript { Melee, Conjurer0, Magician0, Conjurer1, Magician1, Sorcerer0, Necromancer0, RedDragon, BlueDragon, BlackDragon, GreenDragon, Dummy };

class Monster(string name, int ac, int hp, int thac0, int dmgLow, int dmgHigh, int xp, int gold, MonsterScript script, string verb, 
  string image, MonsterFlag flags, int rank, Element resistances, Element vulnerabilities) : IBeing
{
  public string Name { get; } = name;
  public string FullName { get; } = name.DefArticle();  
  public int HP { get; set; } = hp;
  public int MaxHP { get; set; } = hp;
  public int THAC0 { get; } = thac0;
  public int DmgLow { get; } = dmgLow;
  public int DmgHigh { get; } = dmgHigh;
  public int XP { get; } = xp;
  public int Gold { get; } = gold;
  public MonsterScript Script { get; } = script;
  public string Verb { get; } = verb;
  public string Image { get; } = image;
  public MonsterFlag Flags { get; set; } = flags;
  public int Rank { get; set; } = rank;
  public string Condition { get; set; } = "";  
  public List<TempBuff> Buffs { get; set; } = [];
  public int MP { get; set; } = 0;
  public int MaxMP { get; set; } = 0;
  public string RoleName => "Monster";
  public Element Resistances { get; set; } = resistances;
  public Element Vulnerabilities { get; set; } = vulnerabilities;

  int _baseAC { get; } = ac;
  public int AC => _baseAC + this.ACMods();

  public bool Incapacitated => HP < 1;

  public SaveResult RollSavingThrow(int magicPower, Rng rng)
  {
    int roll = Rank + rng.Next(8);
    int margin = roll - magicPower;

    if (margin < 0)
      return SaveResult.Failure;
    else if (margin <= 4)
      return SaveResult.Partial;
    else
      return SaveResult.Success;
  }

  public string ReceiveDmg(List<(int Dmg, Element Type)> damages)
  {
    string s = "";
    
    bool fireResistance = Buffs.Any(b => b.Buff == Buff.FireInfusion) || (Element.Fire & Resistances) != Element.None;
    int totalDmg = 0;
    foreach (var (dmg, dmgType) in damages)
    {
      int actualDmg = dmg;

      if (dmgType == Element.Fire)
      {
        if (fireResistance) 
        {
          actualDmg = int.Max(1, actualDmg / 2);
          s += "Flames sputter about them. ";
        }
        else 
        {
          s += "They are engulfed by flames! ";
        }
      }
      else if ((dmgType & Resistances) != Element.None)
      {
        actualDmg = int.Max(1, actualDmg / 2);
        s += "The attack seems less effective! ";
      }

      if ((dmgType & Vulnerabilities) != Element.None)
      {
        actualDmg *= 2;
        s += "The attack was extra vicious! ";
      }

      totalDmg += actualDmg;
    }

    HP = int.Max(HP - totalDmg, 0);
    if (HP < 1)
    {
      Condition = "DEAD";
      s += $"{FullName.Capitalize()} is killed!";
    }

    return s;
  }
  
  public bool HasFlag(MonsterFlag flag) => (Flags & flag) != MonsterFlag.None;
}

enum Monsters
{
  Goblin, Orc, Skeleton, Conjurer0, Magician0, FeralDog, Spider, Ogre, Nomad, Mercenary, Barbarian, Wolf, BlackWidow, 
  Slime, AcidicSlime, HalfOrc, Zombie, Swordsman, Conjurer1, Magician1, Sorcerer0, Necromancer0, OrcChieftain, GreaterOoze, 
  Assassin, Werewolf, Wight, Bladesman, GoblinLord, Ghoul, StoneGiant, Spinner, StoneElemental, Wraith, RedDragon, BlueDragon, 
  GreenDragon, BlackDragon, Decoy, DancingSword
}

class MonsterCatalog
{
  public static Monster Get(Monsters id, Rng rng) => id switch
  {
    Monsters.Slime => new Monster("Slime", 9, rng.Next(3, 8), 19, 1, 4, 60, rng.Next(20, 61), MonsterScript.Melee, "slimes", "slime.png", MonsterFlag.None, 1, Element.Blunt, Element.None),
    Monsters.AcidicSlime => new Monster("Acidic Slime", 9, rng.Next(3, 12), 18, 1, 6, 80, rng.Next(20, 61), MonsterScript.Melee, "slimes", "slime.png", MonsterFlag.Corrosion, 1, Element.Blunt, Element.None),
    Monsters.Goblin => new Monster("Goblin", 10, rng.Next(3, 8), 19, 1, 4, 60, rng.Next(20, 51), MonsterScript.Melee, "attacks", "goblin.png", MonsterFlag.None, 1, Element.None, Element.None),
    Monsters.Orc => new Monster("Orc", 8, rng.Next(3, 12), 18, 2, 8, 90, rng.Next(20, 81), MonsterScript.Melee, "attacks", "orc.png", MonsterFlag.None, 1, Element.None, Element.None),
    Monsters.Skeleton => new Monster("Skeleton", 6, rng.Next(7, 16), 18, 3, 12, 110, rng.Next(20, 81), MonsterScript.Melee, "claws at", "skeleton.png", MonsterFlag.Undead, 1, Element.Slashing | Element.Piercing, Element.Blunt),
    Monsters.FeralDog => new Monster("Feral dog", 7, rng.Next(3, 12), 18, 2, 8, 90, rng.Next(20, 41), MonsterScript.Melee, "bites", "canine.png", MonsterFlag.None, 1, Element.None, Element.None),
    Monsters.Conjurer0 => new Monster("Conjurer", 9, rng.Next(1, 10), 18, 1, 4, 100, rng.Next(25, 61), MonsterScript.Conjurer0, "attacks", "magicuser_yellow.png", MonsterFlag.Ranged, 1, Element.None, Element.None),
    Monsters.Magician0 => new Monster("Magician", 9, rng.Next(1, 10), 18, 1, 4, 100, rng.Next(25, 61), MonsterScript.Magician0, "attacks", "magicuser_green.png", MonsterFlag.Ranged, 1, Element.None, Element.None),
    Monsters.Nomad => new Monster("Nomad", 6, rng.Next(8, 16), 17, 3, 12, 120, rng.Next(40, 121), MonsterScript.Melee, "attacks", "barbarian.png", MonsterFlag.None, 1, Element.None, Element.None),
    Monsters.Mercenary => new Monster("Mercenary", 5, rng.Next(8, 16), 16, 3, 12, 220, rng.Next(100, 181), MonsterScript.Melee, "swings at", "barbarian.png", MonsterFlag.None, 2, Element.None, Element.None),
    Monsters.Barbarian => new Monster("Barbarian", 6, rng.Next(10, 18), 16, 4, 16, 180, rng.Next(50, 141), MonsterScript.Melee, "attacks", "barbarian.png", MonsterFlag.None, 2, Element.None, Element.None),
    Monsters.Spider => new Monster("Spider", 6, rng.Next(5, 12), 17, 3, 12, 120, rng.Next(20, 51), MonsterScript.Melee, "bites", "spider.png", MonsterFlag.None, 1, Element.None, Element.None),    
    Monsters.Wolf => new Monster("Wolf", 6, rng.Next(10, 18), 15, 4, 16, 256, rng.Next(20, 41), MonsterScript.Melee, "bites", "canine.png", MonsterFlag.None, 2, Element.None, Element.None),
    Monsters.BlackWidow => new Monster("Black Widow", 5, rng.Next(2, 19), 15, 5, 20, 1024, rng.Next(75, 151), MonsterScript.Melee, "bites", "spider.png", MonsterFlag.Poison, 2, Element.Poison, Element.None),
    Monsters.HalfOrc => new Monster("Half-Orc", 5, rng.Next(12, 20), 16, 4, 16, 256, rng.Next(120, 161), MonsterScript.Melee, "attacks", "orc.png", MonsterFlag.None, 3, Element.None, Element.None),
    Monsters.Zombie => new Monster("Zombie", 5, rng.Next(12, 20), 16, 5, 20, 512, rng.Next(40, 101), MonsterScript.Melee, "claws at", "ghoul.png", MonsterFlag.Undead, 3, Element.None, Element.None),
    Monsters.Swordsman => new Monster("Swordsman", 4, rng.Next(12, 20), 16, 4, 16, 512, rng.Next(100, 181), MonsterScript.Melee, "slashes at", "knight.png", MonsterFlag.None, 3, Element.None, Element.None),
    Monsters.Conjurer1 => new Monster("Conjurer", 7, rng.Next(5, 15), 16, 3, 12, 512, rng.Next(100, 161), MonsterScript.Conjurer1, "attacks", "magicuser_yellow.png", MonsterFlag.Ranged, 3, Element.None, Element.None),
    Monsters.Magician1 => new Monster("Magician", 7, rng.Next(5, 15), 16, 3, 12, 512, rng.Next(100, 161), MonsterScript.Magician1, "attacks", "magicuser_green.png", MonsterFlag.Ranged, 3, Element.None, Element.None),
    Monsters.Sorcerer0 => new Monster("Sorcerer", 7, rng.Next(1, 10), 16, 3, 12, 768, rng.Next(100, 161), MonsterScript.Sorcerer0, "attacks", "magicuser_purple.png", MonsterFlag.Ranged, 3, Element.None, Element.None),
    Monsters.Necromancer0 => new Monster("Necromancer", 7, rng.Next(1, 10), 16, 3, 12, 768, rng.Next(100, 161), MonsterScript.Necromancer0, "attacks", "magicuser_blue.png", MonsterFlag.Ranged, 3, Element.None, Element.None),
    Monsters.OrcChieftain => new Monster("Orc Chieftain", 4, rng.Next(15, 25), 16, 5, 20, 512, rng.Next(100, 201), MonsterScript.Melee, "attacks", "orc.png", MonsterFlag.None, 3, Element.None, Element.None),
    Monsters.GreaterOoze => new Monster("Greater Ooze", 6, rng.Next(20, 30), 16, 5, 15, 512, rng.Next(20, 61), MonsterScript.Melee, "slimes", "slime.png", MonsterFlag.Corrosion, 3, Element.None, Element.None),
    Monsters.Ogre => new Monster("Ogre", 6, rng.Next(8, 24), 14, 6, 24, 1024, rng.Next(100, 151), MonsterScript.Melee, "swings", "ogre.png", MonsterFlag.None, 3, Element.None, Element.None),
    Monsters.Assassin => new Monster("Assassin", 4, rng.Next(2, 17), 13, 4, 16, 1024, rng.Next(100, 121), MonsterScript.Melee, "slashes at", "barbarian.png", MonsterFlag.None, 4, Element.None, Element.None),
    Monsters.Werewolf => new Monster("Werewolf", 5, rng.Next(4, 20), 14, 5, 20, 1024, rng.Next(20, 81), MonsterScript.Melee, "bites", "canine.png", MonsterFlag.None, 4, Element.None, Element.None),
    Monsters.Bladesman => new Monster("Bladesman", 4, rng.Next(12, 28), 14, 6, 24, 1280, rng.Next(100, 181), MonsterScript.Melee, "slashes at", "knight.png", MonsterFlag.None, 4, Element.None, Element.None),
    Monsters.GoblinLord => new Monster("Goblin Lord", 3, rng.Next(12, 28), 14, 6, 24, 1280, rng.Next(100, 181), MonsterScript.Melee, "attacks", "goblin.png", MonsterFlag.None, 4, Element.None, Element.None),
    Monsters.Wight => new Monster("Wight", 4, rng.Next(6, 22), 14, 5, 20, 1024, rng.Next(50, 121), MonsterScript.Melee, "claws at", "ghoul.png", MonsterFlag.Undead | MonsterFlag.Wither, 4, Element.Necrotic, Element.None),
    Monsters.Spinner => new Monster("Spinner", 4, rng.Next(12, 27), 13, 7, 28, 1792, rng.Next(75, 151), MonsterScript.Melee, "bites", "spider.png", MonsterFlag.Poison, 5, Element.None, Element.None),
    Monsters.Ghoul => new Monster("Ghoul", 1, rng.Next(2, 33), 12, 9, 36, 2304, rng.Next(50, 121), MonsterScript.Melee, "claws at", "ghoul.png", MonsterFlag.Undead | MonsterFlag.Wither, 6, Element.Necrotic, Element.None),
    Monsters.StoneGiant => new Monster("Stone Giant", 3, rng.Next(2, 33), 10, 9, 36, 1792, rng.Next(75, 151), MonsterScript.Melee, "smashes", "ogre.png", MonsterFlag.None, 6, Element.None, Element.None),
    Monsters.StoneElemental => new Monster("Stone Elemental", 2, rng.Next(2, 33), 11, 8, 32, 2048, rng.Next(50, 101), MonsterScript.Melee, "slams", "slime.png", MonsterFlag.None, 6, Element.Piercing | Element.Slashing, Element.None),
    Monsters.Wraith => new Monster("Wraith", 0, rng.Next(10, 42), 11, 11, 44, 2060, rng.Next(50, 101), MonsterScript.Melee, "claws at", "ghoul.png", MonsterFlag.Undead | MonsterFlag.Possession, 7, Element.Necrotic, Element.None),
    Monsters.RedDragon => new Monster("Red Dragon", 1, rng.Next(14, 45), 10, 4, 44, 2560, rng.Next(500, 10001), MonsterScript.RedDragon, "bites", "dragon.png", MonsterFlag.Dragon, 7, Element.Fire, Element.None),
    Monsters.BlueDragon => new Monster("Blue Dragon", 1, rng.Next(14, 45), 10, 4, 44, 2560, rng.Next(500, 10001), MonsterScript.BlueDragon, "bites", "dragon.png", MonsterFlag.Dragon, 7, Element.Lightning, Element.None),
    Monsters.GreenDragon => new Monster("Green Dragon", 1, rng.Next(14, 45), 10, 4, 44, 2816, rng.Next(500, 10001), MonsterScript.GreenDragon, "bites", "dragon.png", MonsterFlag.Dragon, 7, Element.Poison, Element.None),
    Monsters.BlackDragon => new Monster("Black Dragon", 1, rng.Next(14, 45), 10, 4, 44, 2816, rng.Next(500, 10001), MonsterScript.BlackDragon, "bites", "dragon.png", MonsterFlag.Dragon, 7, Element.Acid, Element.None),
    Monsters.Decoy => new Monster("Decoy", 10, rng.Next(2, 33), 12, 0, 0, 0, 0, MonsterScript.Dummy, "", "ghoul.png", MonsterFlag.Illusion, 1, Element.None, Element.None),
    Monsters.DancingSword => new Monster("Dancing Sword", -3, 20, 11, 5, 30, 0, 0, MonsterScript.Melee, "stabs", "knight.png", MonsterFlag.Temporary, 6, Element.None, Element.None),
    _ => throw new Exception($"Unknown monster id {id}")  
  };
}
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

using System.Text.Json.Serialization;

namespace BardsTaleKnockOff;

enum Lineage { Human, Orc, Dwarf, Gnome, Elf, Goblin }

[Flags]
enum Role
{
  Warrior = 1 << 0, Rogue = 1 << 1, Hunter = 1 << 2, Conjurer = 1 << 3, Magician = 1 << 4,
  Sorcerer = 1 << 5, Necromancer = 1 << 6, Trickster = 1 << 7, Archer = 1 << 8,
  Paladin = 1 << 9
}

class Character : IBeing
{
  public const int INVENTORY_SLOTS = 12;

  public required string Name { get; init; }
  public required Lineage Lineage { get; init; }
  public required Role Role { get; set; }

  public int HP { get; set; }
  public int BaseHP { get; set; }
  public int MaxHP => BaseHP + int.Max(StatToMod(Con) * Level, Level);

  public int MP { get; set; }
  public int BaseMP { get; set; }
  public int MaxMP
  {
    get
    {
      if (BaseMP == 0)
        return 0;

      if (Role == Role.Warrior)
        return BaseMP;

      return BaseMP + int.Max(StatToMod(Lore) * Level, Level);
    }
  }
  
  public string FullName => Name;

  public string Condition { get; set; } = "";

  public int Str { get; set; }
  public int Dex { get; set; }
  public int Con { get; set; }
  public int Lore { get; set; }
  public int Luck { get; set; }
  public int Gold { get; set; }
  public int XP { get; set; }
  public int Level { get; set; }
  public int AbilityPoints { get; set; } = 0;
  public int CritChance { get; set; } = 0;

  public int ConjurerSpellLevel { get; set; } = 0;
  public int MagicianSpellLevel { get; set; } = 0;
  public int SorcererSpellLevel { get; set; } = 0;
  public int NecromancerSpellLevel { get; set; } = 0;
  public int TricksterSpellLevel { get; set; } = 0;
  public int PaladinSpellLevel { get; set; } = 0;
  public int WarriorManeuverLevel { get; set; } = 0;

  public int Resurrections { get; set; } = 0;
  public bool PermanentlyDead { get; set; } = false;

  public List<TempBuff> Buffs { get; set; } = [];

  public string RoleName => Role.ToString();

  // Conditions that take a character out of action. Add STONED etc. here.
  public bool Incapacitated => Condition is "DEAD";

  public int THAC0 => Role switch
  {
    Role.Warrior or Role.Paladin or Role.Archer => int.Max(1, 20 - Level),
    Role.Rogue or Role.Trickster => int.Max(1, 20 - Level / 2),
    Role.Hunter => int.Max(1, 17 - Level / 2),
    Role.Conjurer or Role.Magician or Role.Sorcerer or Role.Necromancer => int.Max(1, 20 - Level / 3),
    _ => throw new Exception($"Unknown role: {Role}!"),
  };

  [JsonIgnore]
  public Item? EquippedWeapon
  {
    get
    {
      if (Inventory[0] is InvSlot slot && slot.Equipped && ItemCatalog.Item(slot.Id) is Item item && item.Type == ItemType.Weapon)
        return item;
      else
        return null;
    }
  }

  [JsonIgnore]
  public Item? EquippedBow
  {
    get
    {
      foreach (var s in Inventory.OfType<InvSlot>())
      {
        if (s.Equipped && ItemCatalog.Item(s.Id) is Item item && item.Type == ItemType.Bow)
          return item;
      }

      return null;
    }
  }

  public bool HasAmmunition()
  {
    foreach (var s in Inventory.OfType<InvSlot>())
    {
      if (ItemCatalog.Item(s.Id) is Item item && item.Type == ItemType.Ammunition)
        return true;
    }

    return false;
  }


  [JsonIgnore]
  public int AC
  {
    get
    {
      int ac = 10 - StatToMod(Dex);
      foreach (var inv in Inventory.OfType<InvSlot>())
      {
        if (inv.Equipped)
          ac -= ItemCatalog.Item(inv.Id).ACMod;
      }

      ac += this.ACMods();

      return ac;
    }
  }

  public int NumOfMeleeAttacks => Role switch
  {
    Role.Warrior => Level / 4 + 1,
    Role.Paladin => Level / 5 + 1,
    Role.Archer => Level / 7 + 1,
    _ => 1,
  };

  public int DisarmTrap => Role switch
  {
    Role.Rogue => int.Min(30 + Level * 5, 99),
    Role.Trickster => int.Min(45 + (Level - 3) * 3, 99),
    Role.Hunter => 45,
    _ => 0
  };

  public int HideInShadows
  {
    get
    {
      int score;

      switch (Role)
      {
        case Role.Trickster:
        case Role.Hunter:
          score = 15 + 5 * int.Max(Level - 2, 3);
          break;
        case Role.Rogue:
          score = 15 + 5 * Level;
          break;
        default:
          return 0;
      }

      if (Lineage == Lineage.Gnome || Lineage == Lineage.Goblin)
        score += 5;
      if (Dex > 16)
        score += 10;

      return int.Min(99, score);
    }
  }

  public int MaxSpellLevel
  {
    get
    {
      if (Role == Role.Trickster || Role == Role.Paladin)
        return Level >= 11 ? 3 : Level >= 7 ? 2 : 1;
      else
        return int.Clamp((int)Math.Round(Level / 2.0, MidpointRounding.AwayFromZero), 1, 13);
    }
  }

  public InvSlot?[] Inventory { get; init; } = new InvSlot?[INVENTORY_SLOTS];

  public string ReceiveDmg(List<(int Dmg, Element Type)> damages)
  {
    List<string> msgs = [];
    bool fireResistance = Buffs.Any(b => b.Buff == Buff.FireInfusion);
    
    int totalDmg = 0;
    foreach (var (dmg, dmgType) in damages)
    {
      int actualDmg = dmg;
      
      if (dmgType == Element.Fire)
      {
        if (fireResistance)
        {
          actualDmg = int.Max(1, actualDmg / 2);
          msgs.Add("Flames sputter about them!");
        }
        else
        {
          msgs.Add("They are engulfed in flames!");
        }
      }
       
      totalDmg += actualDmg;
    }

    HP = int.Max(HP - totalDmg, 0);
    if (HP < 1)
    {
      Condition = "DEAD";
      msgs.Add($"{Name} is killed!");
    }

    return string.Join(" ", msgs);
  }

  public bool UseableItems
  {
    get
    {
      foreach (var slot in Inventory.OfType<InvSlot>())
      {
        var item = ItemCatalog.Item(slot.Id);
        if (item.Useable && item.Type != ItemType.Ammunition)
          return true;
        else if (item.Type == ItemType.Ammunition && EquippedBow is not null)
          return true;
      }

      return false;
    }
  }

  public bool InventoryFull => !Inventory.Any(s => s is null);

  public bool AddItem(int id, int count, int itemCharges)
  {
    Item item = ItemCatalog.Item(id);
    if (item.Stackable)
    {
      for (int j = 0; j < INVENTORY_SLOTS; j++)
      {
        if (Inventory[j] is InvSlot islot && islot.Id == id)
        {
          Inventory[j] = islot with { Count = islot.Count + count };
          return true;
        }
      }
    }

    int slot = Array.IndexOf(Inventory, null);
    if (slot < 0)
      return false;
    Inventory[slot] = new(id, false, count, itemCharges);

    return true;
  }

  public static int StatToMod(int stat) => (int)Math.Floor((stat - 10.0) / 2);

  public bool Resurrect(Rng rng)
  {
    if (rng.Next(100) >= Resurrections * 2)
    {
      HP = 1;
      ++Resurrections;
      Condition = "";

      return true;
    }
    else
    {
      PermanentlyDead = true;
      return false;
    }
  }

  public int MagicPower
  {
    get
    {
      int score = 2 + int.Min(Level / 2, 18) + int.Max(StatToMod(Luck), 1);
      switch (Role)
      {
        case Role.Sorcerer:
        case Role.Necromancer:
          score += 3;
          break;
        case Role.Magician:
        case Role.Conjurer:
        case Role.Trickster:
          score += 2;
          break;
        case Role.Paladin:
          if (Level < 4) score += 1;
          else if (Level < 10) score += 2;
          else if (Level < 18) score += 3;
          else if (Level < 26) score += 4;
          else if (Level < 30) score += 5;
          else score += 6;
          break;
        default:
          score += 1;
          break;
      }

      // Eventually items like Luckshields will affect the score
      // foreach (var inv in Inventory.OfType<InvSlot>())
      // {
      //   if (inv.Equipped && )
      // }

      return score;
    }
  }

  public SaveResult RollSavingThrow(int monsterRank, Rng rng)
  {
    int roll = monsterRank + rng.Next(8);
    int margin = MagicPower - roll;

    if (margin < 0)
      return SaveResult.Failure;
    else if (margin <= 4)
      return SaveResult.Partial;
    else
      return SaveResult.Success;
  }

  public void LevelUp(Rng rng)
  {
    int nextLevel = Level + 1;
    int newHP = 0;
    switch (Role)
    {
      case Role.Warrior:
        newHP = rng.Next(4, 17);
        if (nextLevel % 2 == 0)
          AbilityPoints += 1;        
        if (nextLevel == 7)
        {
          AbilityPoints += 1;
          WarriorManeuverLevel = 1;
          BaseMP = 3;
          MP = 3;
        }
        else if (nextLevel > 7)
        {
          BaseMP += 1;
          MP += 1;
        }

        if (nextLevel == 9)
          WarriorManeuverLevel = 2;

        if (nextLevel == 11)
          AbilityPoints += 1;
        break;
      case Role.Paladin:
        newHP = rng.Next(4, 17);
        if (nextLevel % 2 == 0)
          AbilityPoints += 1;
        if (nextLevel == 7)
          PaladinSpellLevel = 2;
        break;
      case Role.Archer:
        newHP = rng.Next(4, 17);
        CritChance += rng.Next(1, 32);
        if (nextLevel % 2 == 0)
          AbilityPoints += 1;
        break;
      case Role.Hunter:
        newHP = rng.Next(1, 9);
        CritChance += rng.Next(1, 32);
        if (nextLevel % 2 == 0)
          AbilityPoints += 1;
        break;
      case Role.Rogue:
      case Role.Trickster:
        newHP = rng.Next(1, 9);
        if (nextLevel % 2 == 0)
          AbilityPoints += 1;
        break;
      case Role.Magician:
      case Role.Conjurer:
        newHP = rng.Next(1, 5);
        if (nextLevel % 4 == 0)
          AbilityPoints += 1;
        break;
      case Role.Sorcerer:
      case Role.Necromancer:
        newHP = rng.Next(1, 7);
        if (nextLevel % 4 == 0)
          AbilityPoints += 1;
        break;
    }

    int hpDelta = MaxHP - HP;
    int mpDelta = MaxMP - MP;

    ++Level;

    BaseHP += newHP;
    HP = MaxHP - hpDelta;

    if (BaseMP > 0 &&  Role != Role.Warrior)
    {
      int newMP = rng.Next(1, 5);
      BaseMP += newMP;
      MP = MaxMP - mpDelta;
    }
  }

  public void ClearMagicalBuffs() => Buffs = [.. Buffs.Where(b => b.Buff is Buff.EbenezumEscape or Buff.Hiding or Buff.Defending)];
}

class XPTable
{
  // XP needed to reach each level, starting at level 2
  static readonly int[] _fighterXP = [2000, 4000, 7000, 10_000, 15_000, 20_000, 30_000, 50_000, 80_000, 110_000, 150_000];
  static readonly int[] _rogueXP = [1750, 3500, 6000, 9_000, 13_000, 17_500, 26_000, 43_000, 60_000, 95_000, 130_000];
  static readonly int[] _magicianXP = [2500, 5000, 9000, 13_000, 18_000, 23_000, 35_000, 60_000, 110_000, 160_000, 220_000];   // Conjurer, Magician
  static readonly int[] _sorcererXP = [7000, 15_000, 25_000, 40_000, 60_000, 80_000, 100_000, 130_000, 170_000, 220_000, 300_000];   // Sorcerer, Wizard

  static int[] _table(Role role) => role switch
  {
    Role.Warrior or Role.Paladin or Role.Archer => _fighterXP,
    Role.Rogue or Role.Hunter or Role.Trickster => _rogueXP,
    Role.Conjurer or Role.Magician => _magicianXP,
    Role.Sorcerer or Role.Necromancer => _sorcererXP,
    _ => throw new Exception($"Unknown role: {role}!"),
  };

  static int XPForLevel(Role role, int level) => _table(role)[level - 2];

  public static int Needed(Role role, int level) => role switch
  {
    Role.Warrior or Role.Paladin or Role.Archer or Role.Rogue
      or Role.Hunter or Role.Trickster => level > 12 ? level * 200_000 : XPForLevel(role, level),
    Role.Conjurer or Role.Magician => level > 12 ? level * 220_000 : XPForLevel(role, level),
    Role.Sorcerer or Role.Necromancer => level > 12 ? level * 300_000 : XPForLevel(role, level),
    _ => throw new Exception($"Unknown role: {role}!"),
  };
}

enum PartySlot { Special = int.MaxValue, Slot1 = 1, Slot2 = 2, Slot3 = 3, Slot4 = 4, Slot5 = 5, Slot6 = 6, None = int.MinValue }

class Party
{
  public const int MAX_PARTY_SIZE = 6;

  // The roster's "S" slot, shown above the six regular members.
  public IBeing? Special { get; set; }
  public Character?[] Members { get; } = new Character?[MAX_PARTY_SIZE];

  public int Count => Members.Count(m => m is not null);
  public int Alive => Members.Count(m => m is not null && !m.Incapacitated);

  public bool IsFull => Count == MAX_PARTY_SIZE;
  public bool Contains(Character c) => Members.Contains(c);

  public List<TempBuff> Buffs = [];

  public HashSet<int> QuestItems = [];

  public IBeing? Slot(PartySlot slot)
  {
    if (slot == PartySlot.Special)
      return Special;
    else if (slot == PartySlot.None)
      return null;
    else if (slot < PartySlot.Slot1 || slot > PartySlot.Slot6)
      return null;
      
    int slotNum = (int)slot - 1;

    return Members[slotNum];
  }

  public bool Add(Character c)
  {
    int slot = Array.IndexOf(Members, null);
    if (slot < 0)
      return false;
    Members[slot] = c;

    return true;
  }

  public List<IBeing> ActiveMembers()
  {
    List<IBeing> members = [];
    if (Special is IBeing b && !b.Incapacitated)
      members.Add(Special);
    members.AddRange(Members.OfType<Character>().Where(c => !c.Incapacitated));

    return members;
  }

  public bool HasBuff(Buff buff) => Buffs.Any(b => b.Buff == buff);

  public bool HasLight()
  {
    foreach (var b in Buffs)
    {
      switch (b.Buff)
      {
        case Buff.Torch:
        case Buff.MageFlame:
        case Buff.SteelLight:
        case Buff.Revelation:
        case Buff.GreaterRevelation:
          return true;
      }
    }

    return false;
  }

  public string GiveItem(int itemId, Rng rng)
  {
    Item item = ItemCatalog.Item(itemId);

    if (item.Type == ItemType.Quest)
    {
      QuestItems.Add(itemId);
      return $"The party picks up {item.Name.DefArticle()}.";
    }
    else
    {
      List<Character> party = [];
      for (int j = 0; j < MAX_PARTY_SIZE; j++)
      {
        if (Members[j] is Character c && !c.InventoryFull && !c.Incapacitated)
          party.Add(c);
      }

      if (party.Count == 0)
        return "";


      var finder = party[rng.Next(party.Count)];
      int count = itemId == ItemCatalog.ARROW ? 10 : 1;
      string s = $"{finder.Name} finds ";
      s += count > 1 ? $"{count} {item.Name.Pluralize()}" : item.Name.IndefArticle();
      finder.AddItem(itemId, count, item.DefaultCharges);

      return s;
    }
  }

  public void CheckBuffs(ulong turn)
  {
    Buffs = [.. Buffs.Where(b => b.ExpiresOn > turn)];
    foreach (Character c in Members.OfType<Character>())
    {
      c.Buffs = [.. c.Buffs.Where(b => b.ExpiresOn > turn)];
    }
  }

  public void ClearCombatBuffs()
  {
    for (int j = 0; j < Count; j++)
    {
      if (Members[j] is Character c)
        c.Buffs = [.. c.Buffs.Where(b => !b.CombatOnly)];
    }
  }

  public void PoolGold(Character c)
  {
    for (int j = 0; j < MAX_PARTY_SIZE; j++)
    {
      if (Members[j] == c)
      {
        PoolGold((PartySlot)(j + 1));
        break;
      }
    }
  }

  public void PoolGold(PartySlot slot)
  {
    if (Slot(slot) is not Character c)
      return;

    int total = 0;
    foreach (Character other in Members.OfType<Character>())
    {
      total += other.Gold;
      other.Gold = 0;
    }

    c.Gold = total;
  }

  public void RemoveAt(int slot)
  {
    for (int i = slot; i < MAX_PARTY_SIZE - 1; i++)
      Members[i] = Members[i + 1];
    Members[MAX_PARTY_SIZE - 1] = null;
  }

  public void MoveIncapacitatedToBack()
  {
    List<Character> active = [.. Members.OfType<Character>().Where(c => !c.Incapacitated)];
    List<Character> downed = [.. Members.OfType<Character>().Where(c => c.Incapacitated)];
    List<Character> ordered = [.. active, .. downed];

    for (int i = 0; i < MAX_PARTY_SIZE; i++)
      Members[i] = i < ordered.Count ? ordered[i] : null;
  }

  public void StatusEffects(GameState gs)
  {
    if (gs.Turn % 3 == 0)
    {
      foreach (var c in Members.OfType<Character>())
      {
        if (c.Condition == "POISONED")
        {
          string s = c.ReceiveDmg([(1, Element.None)]);
          if (s != "")
            gs.Say(s);
          gs.Alert = DateTime.UtcNow.AddMilliseconds(500);
        }
      }
    }
  }

  public void ClearLightSources()
  {
    Buffs = [.. Buffs.Where(b => !IsLight(b.Buff))];

    static bool IsLight(Buff buff) => buff switch
    {
      Buff.MageFlame or Buff.SteelLight or Buff.Torch or Buff.Revelation or Buff.GreaterRevelation => true,
      _ => false
    };
  }

  public void ClearDivinations() => Buffs = [.. Buffs.Where(b => b.Buff != Buff.AreaEnchant && b.Buff != Buff.LocateTraps)];
}

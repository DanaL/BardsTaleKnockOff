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

enum SpellDuration { NA, Short, Medium, Long, Combat }
enum SpellTarget { None, Self, PartyMember, FullParty, Monsters }
enum SpellContext { Exploring, Combat, Both }

record SpellInfo(string Code, string Name, int Level, int Cost, int Range, SpellDuration Duration, SpellContext Context, Role Role, SpellTarget Target);

class Spells
{
  public static SpellInfo Smite = new("SMTE","Smite", 1, 3, 10, SpellDuration.NA, SpellContext.Combat, Role.Paladin, SpellTarget.Monsters);
  
  static List<SpellInfo> _spells = [
    // Conjurer
    new("MAFL","Mage Flame", 1, 2, 0, SpellDuration.Medium, SpellContext.Exploring, Role.Conjurer, SpellTarget.None),
    new("ARFI","Arc Fire", 1, 3, 30, SpellDuration.NA, SpellContext.Combat, Role.Conjurer, SpellTarget.Monsters),
    new("SOSH","Sorcerer Shield", 1, 3, 0, SpellDuration.Combat, SpellContext.Combat, Role.Conjurer, SpellTarget.Self),
    new("TRZP","Trap Zap", 1, 2, 3, SpellDuration.NA, SpellContext.Exploring, Role.Conjurer, SpellTarget.None),
    new("FRFO","Freeze Foes", 2, 3, 90, SpellDuration.NA, SpellContext.Combat, Role.Conjurer, SpellTarget.Monsters),
    new("MACO","Magic Compass", 2, 3, 0, SpellDuration.Medium, SpellContext.Exploring, Role.Conjurer, SpellTarget.None),
    new("BASK","Battleskill", 2, 4, 0, SpellDuration.Combat, SpellContext.Combat, Role.Conjurer, SpellTarget.PartyMember),
    new("WOHL","Word of Healing", 2, 4, 0, SpellDuration.NA, SpellContext.Both, Role.Conjurer, SpellTarget.PartyMember),
    new("LERE","Lesser Revelation", 3, 5, 0, SpellDuration.Long, SpellContext.Exploring, Role.Conjurer, SpellTarget.None),
    new("LEVI","Levitation", 3, 5, 0, SpellDuration.Short, SpellContext.Exploring, Role.Conjurer, SpellTarget.None),
    new("WAST","Warstrike", 3, 5, 20, SpellDuration.NA, SpellContext.Combat, Role.Conjurer, SpellTarget.Monsters),
    new("FLRE","Flesh Restore", 4, 6, 0, SpellDuration.NA, SpellContext.Both, Role.Conjurer, SpellTarget.PartyMember),
    new("INWO","Instant Wolf", 4, 6, 0, SpellDuration.NA, SpellContext.Both, Role.Conjurer, SpellTarget.None),
    new("GRRE","Greater Revelation", 5, 7, 0, SpellDuration.Long, SpellContext.Exploring, Role.Conjurer, SpellTarget.None),
    new("SHSP","Shock Sphere", 5, 7, 30, SpellDuration.NA, SpellContext.Combat, Role.Conjurer, SpellTarget.Monsters),
    new("DASW","Dancing Sword", 5, 8, 0, SpellDuration.Combat, SpellContext.Combat, Role.Conjurer, SpellTarget.None),
    new("INOG","Instant Ogre", 6, 9, 0, SpellDuration.NA, SpellContext.Both, Role.Conjurer, SpellTarget.None),
    new("MALE","Major Levitation", 6, 8, 0, SpellDuration.NA, SpellContext.Both, Role.Conjurer, SpellTarget.None),
    new("FLAN","Flesh Anew", 7, 12, 0, SpellDuration.NA, SpellContext.Both, Role.Conjurer, SpellTarget.FullParty),
    new("APAR","Apport Arcane", 7, 15, 0, SpellDuration.NA, SpellContext.Exploring, Role.Conjurer, SpellTarget.FullParty),

    // Magician
    new("VOPL","Vorpal Plating", 1, 3, 0, SpellDuration.Combat, SpellContext.Combat, Role.Magician, SpellTarget.PartyMember),
    new("AIAR","Air Armour", 1, 3, 0, SpellDuration.Combat, SpellContext.Combat, Role.Magician, SpellTarget.Self),
    new("STLI","Steel Light", 1, 3, 2, SpellDuration.Short, SpellContext.Exploring, Role.Magician, SpellTarget.None),    
    new("SCSI","Scry Site", 1, 2, 0, SpellDuration.NA, SpellContext.Exploring, Role.Magician, SpellTarget.None),
    new("HOWA","Holy Water", 2, 4, 30, SpellDuration.NA, SpellContext.Combat, Role.Magician, SpellTarget.Monsters),
    new("ALAC", "Aurum's Alacrity", 2, 5, 0, SpellDuration.Combat, SpellContext.Combat, Role.Magician, SpellTarget.FullParty),
    new("MAGA","Mage Gaunlets", 2, 5, 0, SpellDuration.Combat, SpellContext.Combat, Role.Magician, SpellTarget.PartyMember),
    new("AREN","Area Enchant", 2, 5, 3, SpellDuration.Short, SpellContext.Exploring, Role.Magician, SpellTarget.None),
    new("MYSH","Mystic Shield", 3, 6, 0, SpellDuration.Medium, SpellContext.Both, Role.Magician, SpellTarget.FullParty),
    new("OGST","Ogre Strength", 3, 6, 0, SpellDuration.Combat, SpellContext.Combat, Role.Magician, SpellTarget.PartyMember),
    new("STFL","Star Flare", 3, 6, 40, SpellDuration.NA, SpellContext.Combat, Role.Magician, SpellTarget.Monsters),
    new("SPTO","Spectre Touch", 4, 8, 70, SpellDuration.NA, SpellContext.Combat, Role.Magician, SpellTarget.Monsters),
    new("DRBR","Dragon Breath", 4, 7, 30, SpellDuration.NA, SpellContext.Combat, Role.Magician, SpellTarget.Monsters),
    new("FIIN","Fire Infusion", 5, 8, 0, SpellDuration.Combat, SpellContext.Combat, Role.Magician, SpellTarget.PartyMember),
    new("STTO","Stone Touch", 5, 8, 10, SpellDuration.NA, SpellContext.Combat, Role.Magician, SpellTarget.Monsters),
    new("YMCA","Mystic Coat of Armour", 6, 10, 0, SpellDuration.NA, SpellContext.Both, Role.Magician, SpellTarget.FullParty),
    new("PHDO", "Phase Door", 6, 9, 0, SpellDuration.NA, SpellContext.Exploring, Role.Magician, SpellTarget.None),
    new("REST","Restoration", 7, 12, 0, SpellDuration.NA, SpellContext.Both, Role.Magician, SpellTarget.FullParty),
    new("DEST","Deathstrike", 7, 14, 10, SpellDuration.NA, SpellContext.Combat, Role.Magician, SpellTarget.Monsters),

    // Sorcerer
    new("MIJA","Mind Jab", 1, 3, 40, SpellDuration.NA, SpellContext.Combat, Role.Sorcerer, SpellTarget.Monsters),
    new("LOTR","Locate Traps", 1, 2, 3, SpellDuration.Short, SpellContext.Exploring, Role.Sorcerer, SpellTarget.None),

    // Wizard
    new("SUDE","Summon Dead", 1, 6, 0, SpellDuration.NA, SpellContext.Both, Role.Necromancer, SpellTarget.None),
    new("REDE","Repel Dead", 1, 6, 40, SpellDuration.NA, SpellContext.Combat, Role.Necromancer, SpellTarget.Monsters),

    // Trickster
    new("SOST","Soft Step", 1, 2, 0, SpellDuration.Medium, SpellContext.Exploring, Role.Trickster, SpellTarget.None),    
    new("DECO","Decoy", 2, 4, 0, SpellDuration.NA, SpellContext.Both, Role.Trickster, SpellTarget.None),
    new("SHST","Strike From The Shadows", 2, 5, 90, SpellDuration.NA, SpellContext.Combat, Role.Trickster, SpellTarget.Monsters),

    // Spells shared by sorcerer and trickster
    new("PHBL","Phase Blur", 1, 2, 0, SpellDuration.Combat, SpellContext.Combat, Role.Sorcerer | Role.Trickster, SpellTarget.FullParty),
    new("HYIM","Hyponotic Image", 1, 3, 90, SpellDuration.Combat, SpellContext.Combat, Role.Sorcerer | Role.Trickster, SpellTarget.Monsters),
    
    // Paladin
    new("WOHL","Word of Healing", 1, 4, 0, SpellDuration.NA, SpellContext.Both, Role.Paladin, SpellTarget.PartyMember),
    Smite,
    new("REBU","Rebuke Evil", 2, 5, 50, SpellDuration.NA, SpellContext.Combat, Role.Paladin, SpellTarget.Monsters),

    // Warrior maneuvers
    new("CLEA","Cleave", 1, 1, 10, SpellDuration.NA, SpellContext.Combat, Role.Warrior, SpellTarget.Monsters),
    new("KNOK","Knockback", 2, 2, 10, SpellDuration.NA, SpellContext.Combat, Role.Warrior, SpellTarget.Monsters),
  ];

  // Miscellaneous
  static SpellInfo _flee= new("FLEE","Ebenezum's Escape", 2, 5, 0, SpellDuration.NA, SpellContext.Combat, 
      Role.Sorcerer | Role.Trickster | Role.Conjurer | Role.Necromancer | Role.Magician, SpellTarget.None);

  public static List<SpellInfo> SpellsFor(Character c)
  {
    List<SpellInfo> spells = [];

    spells.AddRange(_spells.Where(s => (s.Role & Role.Conjurer) == Role.Conjurer && s.Level <= c.ConjurerSpellLevel));
    spells.AddRange(_spells.Where(s => (s.Role & Role.Magician) == Role.Magician && s.Level <= c.MagicianSpellLevel));
    spells.AddRange(_spells.Where(s => (s.Role & Role.Sorcerer) == Role.Sorcerer && s.Level <= c.SorcererSpellLevel));
    spells.AddRange(_spells.Where(s => (s.Role & Role.Necromancer) == Role.Necromancer && s.Level <= c.NecromancerSpellLevel));
    spells.AddRange(_spells.Where(s => (s.Role & Role.Trickster) == Role.Trickster && s.Level <= c.TricksterSpellLevel));
    spells.AddRange(_spells.Where(s => (s.Role & Role.Paladin) == Role.Paladin && s.Level <= c.PaladinSpellLevel));
    spells.AddRange(_spells.Where(s => (s.Role & Role.Warrior) == Role.Warrior && s.Level <= c.WarriorManeuverLevel));

    if (c.Buffs.Any(b => b.Buff == Buff.EbenezumEscape))
      spells.Add(_flee);
      
    return [.. spells.OrderBy(s => s.Level).ThenBy(s => s.Name)];
  }
}

class SpellResolver(List<MonsterGroup> foes, Battle battle)
{
  public const int DURATION_SHORT = 500;
  public const int DURATION_MEDIUM = 1000;
  public const int DURATION_LONG = 1500;

  public List<string> Cast(SpellInfo spell, Character caster, Rng rng, int monsterGroup, IBeing? target, GameState gs)
  {
    List<string> msgBuffer = [];
    string s;

    switch (spell.Code)
    {
      case "ARFI":
        msgBuffer.AddRange(Arfi(caster, monsterGroup, spell.Cost, rng, gs));
        break;
      case "AIAR":
        caster.MP -= spell.Cost;
        if (!caster.Buffs.Any(b => b.Buff == Buff.AirArmour))
          caster.Buffs.Add(new TempBuff(Buff.AirArmour, ulong.MaxValue, true));
        break;
      case "ALAC":
        Alacrity(caster, gs, spell.Cost);
        break;
      case "AREN":        
        caster.MP -= spell.Cost;
        gs.Party.ClearDivinations();
        gs.Party.Buffs.Add(new TempBuff(Buff.AreaEnchant, gs.Turn + DURATION_SHORT, false));
        break;
      case "BASK":
        if (target is not null)
        {
          caster.MP -= spell.Cost;
          if (!target.Buffs.Any(b => b.Buff == Buff.BattleSkill))
            target.Buffs.Add(new TempBuff(Buff.BattleSkill, ulong.MaxValue, true));
        }
        break;
      case "CLEA":
        caster.MP -= spell.Cost;
        if (foes[monsterGroup].Count > 0)
        {
          caster.Buffs.Add(new TempBuff(Buff.Cleave, gs.Turn, true));
          battle.CharacterMeleeAttack(caster, monsterGroup);
        }
        break;
      case "DASW":
        Dasw(caster, spell.Cost, gs, rng);
        break;
      case "DECO":
        Decoy(caster, spell.Cost, gs, rng);
        break;
      case "DEST":
        msgBuffer.AddRange(DeathStrike(caster, monsterGroup, spell.Cost, rng, gs));
        break;
      case "DRBR":
        msgBuffer.AddRange(Drbr(caster, monsterGroup, spell.Cost, rng, gs));
        break;
      case "FLEE":
        caster.MP -= spell.Cost;
        throw new AbortBattleException(caster.Name);
      case "FLRE":
        caster.MP -= spell.Cost;
        msgBuffer.AddRange(FleshRestore(target, rng));
        break;
      case "FLAN":
        caster.MP -= spell.Cost;
        foreach (var b in gs.Party.ActiveMembers())
        {
          msgBuffer.AddRange(FleshRestore(b, rng));
        }
        break;
      case "FIIN":
        if (target is not null)
        {
          caster.MP -= spell.Cost;
          if (!target.Buffs.Any(b => b.Buff == Buff.FireInfusion)) 
          {
            msgBuffer.Add($"{target.FullName.Capitalize()} is surround by flames.");
            target.Buffs.Add(new TempBuff(Buff.FireInfusion, ulong.MaxValue, true));
          }
        }
        break;
      case "FRFO":
        msgBuffer.AddRange(FreezeFoes(caster, monsterGroup, spell.Cost, rng));
        break;
      case "GRRE":
        Grre(caster, gs, spell.Cost);
        break;
      case "HOWA":
        msgBuffer.AddRange(Howa(caster, monsterGroup, spell.Cost, rng, gs));
        break;
      case "HYIM":
        Hyim(caster, monsterGroup, spell.Cost, rng, gs);
        break;
      case "INOG":
        Inog(caster, spell.Cost, gs, rng);
        break;
      case "INWO":
        Inwo(caster, spell.Cost, gs, rng);
        break;
      case "MACO":
        caster.MP -= spell.Cost;
        gs.Party.Buffs = [.. gs.Party.Buffs.Where(b => b.Buff != Buff.Compass)];
        gs.Party.Buffs.Add(new TempBuff(Buff.Compass, gs.Turn + DURATION_MEDIUM, false));
        break;
      case "KNOK":
        msgBuffer.AddRange(Knockback(caster, monsterGroup, spell.Cost, rng, gs));
        break;
      case "LERE":
        Lere(caster, gs, spell.Cost);
        break;
      case "LEVI":
        Levi(caster, gs.Turn + DURATION_SHORT, gs, spell.Cost);
        break;
      case "LOTR":        
        caster.MP -= spell.Cost;
        gs.Party.ClearDivinations();
        gs.Party.Buffs.Add(new TempBuff(Buff.LocateTraps, gs.Turn + DURATION_SHORT, false));
        break;
      case "MAFL":
        Mafl(caster, gs, spell.Cost);
        break;
      case "MAGA":
        if (target is not null)
        {
          caster.MP -= spell.Cost;
          if (!target.Buffs.Any(b => b.Buff == Buff.MageGauntlets))
            target.Buffs.Add(new TempBuff(Buff.MageGauntlets, ulong.MaxValue, true));
        }
        break;
      case "MALE":
        Levi(caster, ulong.MaxValue, gs, spell.Cost);
        break;
      case "MIJA":
        msgBuffer.AddRange(Mija(caster, monsterGroup, spell.Cost, rng, gs));
        break;
      case "MYSH":
        Mysh(caster, gs, gs.Turn + DURATION_MEDIUM, spell.Cost);
        break;
      case "OGST":
        if (target is not null)
        {
          caster.MP -= spell.Cost;
          if (!target.Buffs.Any(b => b.Buff == Buff.OgreStrength))
            target.Buffs.Add(new TempBuff(Buff.OgreStrength, ulong.MaxValue, true));
        }
        break;
      case "PHBL":
        Phbl(caster, gs, spell.Cost);
        break;
      case "PHDO":
        s = PhaseDoor(caster, gs, spell.Cost);
        if (s != "")
          msgBuffer.Add(s);
        break;
      case "REDE":
        msgBuffer.AddRange(Rede(caster, monsterGroup, spell.Cost, rng, gs));
        break;
      case "REBU":
        msgBuffer.AddRange(Rebu(caster, monsterGroup, spell.Cost, rng, gs));
        break;
      case "REST":
        msgBuffer.Add("The party is Restored!");
        caster.MP -= spell.Cost;
        foreach (var b in gs.Party.ActiveMembers())
        {
          b.HP = b.MaxHP;
          if (b.Condition == "POISONED")
            b.Condition = "";
        }
        break;
      case "SCSI":
        caster.MP -= spell.Cost;
        s = "You are ";
        if (gs.CurrRegion == "town")
          s += $"in town at X {gs.X}, Y {gs.Y}. ";
        else
          s += $"on level {gs.CurrLevel + 1} at X {gs.X}, Y {gs.Y}. ";
        s += $"You face {gs.Facing}.";
        gs.Say(s);

        if (gs.CurrRegion == "town")
        {
          var (h, m) = gs.CurrTime();
          gs.Say($"The time is {h}:{m.ToString().PadLeft(2, '0')}.");
        }
        break;
      case "SHSP":
        msgBuffer.AddRange(Shsp(caster, monsterGroup, spell.Cost, rng, gs));
        break;
      case "SMTE":
        caster.MP -= spell.Cost;
        if (foes[monsterGroup].Count > 0)
        {
          caster.Buffs.Add(new TempBuff(Buff.Smite, gs.Turn, true));
          battle.CharacterMeleeAttack(caster, monsterGroup);
        }
        break;
      case "SHST":
        caster.MP -= spell.Cost;
        if (foes[monsterGroup].Count > 0)
        {
          caster.Buffs.Add(new TempBuff(Buff.ShadowStrike, gs.Turn, true));
          battle.CharacterMeleeAttack(caster, monsterGroup);
        }
        break;
      case "SOSH":
        caster.MP -= spell.Cost;
        if (!caster.Buffs.Any(b => b.Buff == Buff.SorcShield))
          caster.Buffs.Add(new TempBuff(Buff.SorcShield, ulong.MaxValue, true));
        break;
      case "SOST":
        caster.MP -= spell.Cost;
        if (!gs.Party.Buffs.Any(b => b.Buff == Buff.SoftStep))
          gs.Party.Buffs.Add(new TempBuff(Buff.SoftStep, gs.Turn + DURATION_MEDIUM, false));
        break;
      case "SPTO":
        msgBuffer.AddRange(SpectreTouch(caster, monsterGroup, spell.Cost, rng, gs));
        break;
      case "STFL":
        msgBuffer.AddRange(Stfl(caster, monsterGroup, spell.Cost, rng, gs));
        break;
      case "STLI":
        Stli(caster, spell.Cost, gs);
        break;
      case "STTO":
        msgBuffer.AddRange(StoneTouch(caster, monsterGroup, spell.Cost, rng, gs));
        break;
      case "SUDE":
        msgBuffer.Add(Sude(caster, spell.Cost, gs, rng));
        break;
      case "TRZP":
        Trzp(caster, spell.Cost, gs);
        break;
      case "WAST":
        msgBuffer.AddRange(Wast(caster, monsterGroup, spell.Cost, rng, gs));
        break;
      case "WOHL":
        if (target is not null && target.Condition != "DEAD")
        {
          caster.MP -= spell.Cost;
          int hp = rng.Next(2, 9);
          target.HP = int.Min(target.HP + hp, target.MaxHP);
          msgBuffer.Add($"{target.Name} is healed for {hp} hp.");
        }
        break;
      case "VOPL":
        if (target is not null)
        {
          caster.MP -= spell.Cost;
          if (!target.Buffs.Any(b => b.Buff == Buff.VorpalPlating))
            target.Buffs.Add(new TempBuff(Buff.VorpalPlating, ulong.MaxValue, true));
        }
        break;
      case "YMCA":
        Mysh(caster, gs, ulong.MaxValue, spell.Cost);
        break;
      default:
        throw new Exception($"Unknown spell: {spell.Code}!");
    }

    return msgBuffer;
  }

  static void Trzp(Character caster, int cost, GameState gs)
  {
    caster.MP -= cost;
    var (dx, dy) = gs.Facing.Delta();
    int x = gs.X;
    int y = gs.Y;

    for (int j = 0; j < 4; j++)
    {
      Tile tile = gs.CurrMap.TileAt(x, y);
      if (tile.Feature.IsTrap())
      {
        Tile untrapped = tile with { Feature = Feature.None };
        gs.CurrMap.SetTile(x, y, untrapped);
      }

      x += dx;
      y += dy;
    }
  }

  List<string> Hyim(Character caster, int monsterGroup, int cost, Rng rng, GameState gs)
  {
    List<string> msgs = [];

    caster.MP -= cost;
    foreach (Monster m in foes[monsterGroup].Monsters)
    {
      if (m.RollSavingThrow(caster.MagicPower, rng) == SaveResult.Success)
      {
        msgs.Add($"{m.Name.IndefArticle().Capitalize()} resists!");
      }
      else if (!m.Buffs.Any(b => b.Buff == Buff.Hypnotized))
      {
        m.Buffs.Add(new(Buff.Hypnotized, gs.Turn + 1, true));
        msgs.Add($"{m.Name.IndefArticle().Capitalize()} becomes hypnotized!");
      }
    }

    return msgs;
  }

  string Inwo(Character caster, int cost, GameState gs, Rng rng)
  {
    caster.MP -= cost;
    gs.Party.Special = MonsterCatalog.Get(Monsters.Wolf, rng);
    
    return $"{caster.FullName} conjures a wolf!";
  }

  string Dasw(Character caster, int cost, GameState gs, Rng rng)
  {
    caster.MP -= cost;
    gs.Party.Special = MonsterCatalog.Get(Monsters.DancingSword, rng);
    
    return $"{caster.FullName} summons a Dancing Sword!";
  }

  string Inog(Character caster, int cost, GameState gs, Rng rng)
  {
    caster.MP -= cost;
    gs.Party.Special = MonsterCatalog.Get(Monsters.Ogre, rng);
    
    return $"{caster.FullName} conjures an Ogre!";
  }

  string Decoy(Character caster, int cost, GameState gs, Rng rng)
  {
    caster.MP -= cost;
    gs.Party.Special = MonsterCatalog.Get(Monsters.Decoy, rng);
    
    return $"{caster.FullName} creates a decoy!";
  }

  List<string> FleshRestore(IBeing? target, Rng rng)
  {
    List<string> msgs = [];

    if (target is not null && target.Condition != "DEAD")
    {      
      int hp = rng.Next(1, 7) + rng.Next(1, 7) + rng.Next(1, 7) + rng.Next(1, 7);
      target.HP = int.Min(target.HP + hp, target.MaxHP);
      msgs.Add($"{target.Name} is healed for {hp} hp.");
      if (target.Condition == "POISONED")
      {
        target.Condition = "";
        msgs.Add($"{target.FullName.Capitalize()} is no longer poisoned.");
      }
    }

    return msgs;
  }

  public static void Phbl(Character caster, GameState gs, int cost)
  {
    caster.MP -= cost;

    foreach (IBeing c in gs.Party.ActiveMembers())
    {
      if (!c.Buffs.Any(b => b.Buff == Buff.PhaseBlur))
        c.Buffs.Add(new TempBuff(Buff.PhaseBlur, uint.MaxValue, true));
    }
  }

  public static string PhaseDoor(Character caster, GameState gs, int cost)
  {
    caster.MP -= cost;

    (int dx, int dy) = gs.Facing.Delta();
    int nx = gs.X + dx;
    int ny = gs.Y + dy;
    if (gs.CurrTile.EdgeForDir(gs.Facing) != Edge.Wall)
      return "The spell fizzles.";
    if (gs.CurrMap.TileAt(nx, ny).EdgeForDir(gs.Facing.Opposite()) != Edge.Wall)
      return "The spell fizzles.";

    gs.CurrMap.TempOpenSqs[(gs.X, gs.Y, gs.Facing)] = gs.Turn;

    return "";
  }

  public List<string> Rede(Character caster, int monsterGroup, int cost, Rng rng, GameState gs)
  {
    caster.MP -= cost;
    
    if (foes[monsterGroup].Count == 0)
      return [];
    else if (!foes[monsterGroup].Monsters[0].HasFlag(MonsterFlag.Undead))
    {
      return [ "The spell fizzles!"];
    }

    int numDice = 5 + caster.Level - 1;
    int dmg = 0;
    for (int j = 0; j < numDice; j++)
      dmg += rng.Next(8) + 1;
    
    return DmgGroupSpell(caster, monsterGroup, dmg, Element.Holy, "burnt", rng, gs);
  }

  public static void Alacrity(Character caster, GameState gs, int cost)
  {
    caster.MP -= cost;

    foreach (IBeing b in gs.Party.ActiveMembers())
    {
      b.Buffs.Add(new TempBuff(Buff.Alacrity, ulong.MaxValue, true));
    }
  }

  public static void Mysh(Character caster, GameState gs, ulong duration, int cost)
  {
    caster.MP -= cost;

    foreach (IBeing b in gs.Party.ActiveMembers())
    {
      // Mystic Shield and Mystic Coat of Armour can't stack/exist together      
      b.Buffs = [.. b.Buffs.Where(b => b.Buff != Buff.MysticShield)];
      b.Buffs.Add(new TempBuff(Buff.MysticShield, duration, false));
    }
  }
  
  static void Lere(Character caster, GameState gs, int cost)
  {
    caster.MP -= cost;
    gs.Party.ClearLightSources();
    gs.Party.Buffs.Add(new TempBuff(Buff.Revelation, gs.Turn + DURATION_LONG, false));
  }

  static void Grre(Character caster, GameState gs, int cost)
  {
    caster.MP -= cost;
    gs.Party.ClearLightSources();
    gs.Party.Buffs.Add(new TempBuff(Buff.GreaterRevelation, gs.Turn + DURATION_LONG, false));
  }

  static void Levi(Character caster, ulong duration, GameState gs, int cost)
  {
    caster.MP -= cost;
    gs.Party.Buffs = [.. gs.Party.Buffs.Where(b => b.Buff != Buff.Levitation)];
    gs.Party.Buffs.Add(new TempBuff(Buff.Levitation, duration, false));
  }

  static void Mafl(Character caster, GameState gs, int cost)
  {
    caster.MP -= cost;
    gs.Party.ClearLightSources();
    gs.Party.Buffs.Add(new TempBuff(Buff.MageFlame, gs.Turn + DURATION_MEDIUM, false));
  }

  static void Stli(Character caster, int cost, GameState gs)
  {
    gs.Party.ClearLightSources();
    caster.MP -= cost;
    gs.Party.Buffs.Add(new TempBuff(Buff.SteelLight, gs.Turn + DURATION_SHORT, false));
  }

  string Sude(Character caster, int cost, GameState gs, Rng rng)
  {
    caster.MP -= cost;
    Monsters mid = rng.Next(2) == 0 ? Monsters.Skeleton : Monsters.Zombie;
    Monster m = MonsterCatalog.Get(mid, rng);
    gs.Party.Special = m;
    
    return $"{caster.FullName} summons {Util.ResolveName(m, false).ToLower()}.";
  }

  public List<string> Howa(Character caster, int monsterGroup, int cost, Rng rng, GameState gs)
  {
    caster.MP -= cost;

    if (foes[monsterGroup].Count > 0)
    {
      int targetNum = rng.Next(foes[monsterGroup].Count);
      Monster m = foes[monsterGroup].Monsters[targetNum];
      
      if (!m.HasFlag(MonsterFlag.Undead))
      {
        return [ "The spell fizzles!"];
      }
      
      string n = Util.CalcName(m).DefArticle();
      int dmg = rng.Next(6, 25);
      var save = m.RollSavingThrow(caster.MagicPower, rng);
      if (save == SaveResult.Success)
      {
       return [ $"{n.Capitalize()} resists!" ];        
      }
      else if (save == SaveResult.Partial)
      {
        dmg = int.Max(1, dmg / 2);
      }
      
      List<string> msgs = [ $"{n.Capitalize()} is burnt for {dmg} hp!" ];
      Queue<string> q = new();
      battle.DamageMonster(monsterGroup, targetNum, [(dmg, Element.Holy)], gs, q);
      while (q.Count > 0)
        msgs.Add(q.Dequeue());
      return msgs;
    }

    return [];
  }

  public List<string> FreezeFoes(Character caster, int monsterGroup, int cost, Rng rng)
  {
    List<string> msgs = [];

    caster.MP -= cost;
    foreach (Monster m in foes[monsterGroup].Monsters)
    {
      if (m.RollSavingThrow(caster.MagicPower, rng) == SaveResult.Success)
      {
        msgs.Add($"{m.Name.DefArticle().Capitalize()} resists!");
      }
      else
      {
        msgs.Add($"{m.Name.DefArticle().Capitalize()} slows down!");
        m.Buffs.Add(new(Buff.FreezeFoe, ulong.MaxValue, true));
      }
    }

    return msgs;
  }

  List<string> DmgGroupSpell(Character caster, int monsterGroup, int dmg, Element dmgType, string verb, Rng rng, GameState gs)
  {
    List<string> msgs = [];
    // Loop backwards so we don't have to fuss about killed monsters
    for (int j = foes[monsterGroup].Count - 1; j >= 0; j--)
    {
      int individualDmg = dmg;
      var m = foes[monsterGroup].Monsters[j];
      var save = m.RollSavingThrow(caster.MagicPower, rng);
      if (save == SaveResult.Success)
      {
        msgs.Add($"{m.Name.DefArticle().Capitalize()} resists!");
        continue;
      }
      else if (save == SaveResult.Partial)
      {
        individualDmg = int.Max(1, individualDmg / 2);
      }

      Queue<string> q = new();
      q.Enqueue($"{Util.CalcName(m).DefArticle().Capitalize()} is {verb} for {individualDmg} hp!");
      battle.DamageMonster(monsterGroup, j, [(individualDmg, dmgType)], gs, q);
      while (q.Count > 0)
        msgs.Add(q.Dequeue());
    }

    return msgs;
  }

  public List<string> Stfl(Character caster, int monsterGroup, int cost, Rng rng, GameState gs)
  {
    caster.MP -= cost;
    int dmg = rng.Next(10, 41);
    return DmgGroupSpell(caster, monsterGroup, dmg, Element.Lightning, "electrocuted", rng, gs);
  }

  public List<string> Wast(Character caster, int monsterGroup, int cost, Rng rng, GameState gs)
  {
    caster.MP -= cost;
    int dmg = rng.Next(5, 21);
    return DmgGroupSpell(caster, monsterGroup, dmg, Element.Force, "fried", rng, gs);
  }

  public List<string> Knockback(Character caster, int monsterGroup, int cost, Rng rng, GameState gs)
  {
    caster.MP -= cost;

    int count = foes[monsterGroup].Count;
    if (count == 0)
      return [];

    // We'll give the group one save en masse
    Monster m = foes[monsterGroup].Monsters[0];
    var save = m.RollSavingThrow(caster.MagicPower + 2, rng);
    if (save == SaveResult.Success)
    {
      return [ "But they resist!" ];
    }

    foes[monsterGroup].Distance += 20;

    string s = count == 1 ? $"{m.FullName.Capitalize()} is driven back!" : $"{m.FullName.Pluralize().Capitalize()} are driven back!";

    return [s];
  }

  List<string> DmgSingleTargetSpellScales(Character caster, int scale, int monsterGroup, int dmgMin, int dmgMax, Element dmgType, string verb, Rng rng, GameState gs)
  {
    List<string> msgs = [];

    if (foes[monsterGroup].Count > 0)
    {
      int targetNum = rng.Next(foes[monsterGroup].Count);
      int dmg = rng.Next(dmgMin, dmgMax + 1) * scale;
      Monster m = foes[monsterGroup].Monsters[targetNum];
      var save = m.RollSavingThrow(caster.MagicPower, rng);
      if (save == SaveResult.Success)
      {
        return [ "But they resist!" ];
      }
      else if (save == SaveResult.Partial)
      {
        dmg = int.Max(1, dmg / 2);
      }
      
      Queue<string> q = new();
      q.Enqueue($"{Util.CalcName(m).DefArticle().Capitalize()} is {verb} for {dmg} hp!");
      battle.DamageMonster(monsterGroup, targetNum, [(dmg, dmgType)], gs, q);
      while (q.Count > 0)
        msgs.Add(q.Dequeue());
    }

    return msgs;
  }

  public List<string> Arfi(Character caster, int monsterGroup, int cost, Rng rng, GameState gs)
  {
    caster.MP -= cost;
    return DmgSingleTargetSpellScales(caster, caster.Level, monsterGroup, 1, 4, Element.Fire, "fried", rng, gs);    
  }

  public List<string> Mija(Character caster, int monsterGroup, int cost, Rng rng, GameState gs)
  {
    caster.MP -= cost;
    return DmgSingleTargetSpellScales(caster, caster.Level, monsterGroup, 2, 8, Element.Psychic, "blasted", rng, gs);    
  }

  public List<string> SpectreTouch(Character caster, int monsterGroup, int cost, Rng rng, GameState gs)
  {
    caster.MP -= cost;
    return DmgSingleTargetSpellScales(caster, caster.Level, monsterGroup, 15, 60, Element.Necrotic, "drained", rng, gs);    
  }

  public List<string> StoneTouch(Character caster, int monsterGroup, int cost, Rng rng, GameState gs)
  {
    List<string> msgs = [];
    caster.MP -= cost;

    if (foes[monsterGroup].Count > 0)
    {
      int targetNum = rng.Next(foes[monsterGroup].Count);
      Monster m = foes[monsterGroup].Monsters[targetNum];
      SaveResult save = m.RollSavingThrow(caster.MagicPower, rng);
      if (save == SaveResult.Failure)
      {
        msgs.Add("...and it is Stoned!");
        m.Condition = "STONED";
        m.HP = 0;
      }
      else
      {
        msgs.Add("...but it resists!");
      }
    }

    return msgs;
  }

  public List<string> DeathStrike(Character caster, int monsterGroup, int cost, Rng rng, GameState gs)
  {
    List<string> msgs = [];
    caster.MP -= cost;

    if (foes[monsterGroup].Count > 0)
    {
      int targetNum = rng.Next(foes[monsterGroup].Count);
      Monster m = foes[monsterGroup].Monsters[targetNum];

      // In the Bard's Tale 1 manual, Deathstrike seems to be the same as
      // Stone Touch, but more likely to work
      SaveResult save = m.RollSavingThrow(caster.MagicPower + 4, rng);
      if (save == SaveResult.Failure)
      {
        msgs.Add("...and it is killed!");
        m.HP = 0;
      }
      else
      {
        msgs.Add("...but it resists!");
      }
    }

    return msgs;
  }

  public List<string> Drbr(Character caster, int monsterGroup, int cost, Rng rng, GameState gs)
  {
    caster.MP -= cost;
    int dmg = rng.Next(8, 32);
    return DmgGroupSpell(caster, monsterGroup, dmg, Element.Fire, "burnt", rng, gs);
  }

  public List<string> Rebu(Character caster, int monsterGroup, int cost, Rng rng, GameState gs)
  {
    caster.MP -= cost;

    var group = foes[monsterGroup];
    if (group.Count > 0 && !group.Monsters[0].HasFlag(MonsterFlag.Undead | MonsterFlag.Demon))
    {
      return [ "The spell fizzles!" ];
    }
    else
    {
      return DmgSingleTargetSpellScales(caster, caster.Level / 3, monsterGroup, 6, 18, Element.Holy, "rebuked", rng, gs);      
    }
  }

  public List<string> Shsp(Character caster, int monsterGroup, int cost, Rng rng, GameState gs)
  {
    caster.MP -= cost;
    int dmg = rng.Next(8, 32);
    return DmgGroupSpell(caster, monsterGroup, dmg, Element.Lightning, "shocked", rng, gs);
  }
}
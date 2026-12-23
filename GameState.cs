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

class GameState
{
  public Dictionary<string, List<DungeonLevel>> Regions = [];  
  public Party Party { get; set; } = new Party();
  public DateTime Alert { get; set; } = DateTime.MinValue;

  public string CurrRegion { get; set; } = "";
  public int CurrLevel { get; set; }
  public int X { get; set; }
  public int Y { get; set; }
  public Dir Facing { get; set; } = Dir.North;
  
  public ulong Turn { get; set; } = 0;

  public DungeonLevel CurrMap => Regions[CurrRegion][CurrLevel];
  public Tile CurrTile => CurrMap.TileAt(X, Y);
  
  // Text for the info panel, oldest first. The panel shows as many of the
  // most recent lines as fit.
  public List<string> Messages { get; } = [];

  public List<InvSlot> ShoppeInventory { get; set; } = [];
  
  const int MaxMessages = 50;

  // I made life difficult for myself by deciding that Turn 0 of the game is 
  // 8:00am T_T One turn is one minute.
  public const int TURNS_PER_HOUR = 60;                  
  const ulong TURNS_PER_DAY = TURNS_PER_HOUR * 24;
  const ulong START_OFFSET = 8 * TURNS_PER_HOUR; // Turn 0 is 8:00am

  public Dictionary<string, Fact> FactDb { get; set; } = [];

  public int ViewRange
  {
    get
    {
      int range = 0;
      
      if (CurrRegion == "town")
      {
        range = DayTime ? 3 : 1;
      }

      foreach (var buff in Party.Buffs)
      {
        if (buff.Buff == Buff.MageFlame)
          range = int.Max(2, range);
        else if (buff.Buff == Buff.SteelLight)
          range = int.Max(2, range);
        else if (buff.Buff == Buff.Revelation)
          range = int.Max(3, range);
        else if (buff.Buff == Buff.GreaterRevelation)
          range = int.Max(4, range);
        else if (buff.Buff == Buff.Torch)
          range = int.Max(1, range);
      }

      return int.Clamp(range, 0, 4);
    }
  }

  public (int Hour, int Minutes) CurrTime()
  {
    int normalized = (int)((Turn + START_OFFSET) % TURNS_PER_DAY);
    int hour = normalized / TURNS_PER_HOUR;
    int minute = normalized % TURNS_PER_HOUR;

    return (hour, minute);
  }

  public bool DayTime => CurrTime().Hour >= 6 && CurrTime().Hour < 19;
  public bool Sunrise => CurrTime().Hour >= 6 && CurrTime().Hour <= 7;
  public bool Sunset
  {
    get
    {
      (int hour, int minutes) = CurrTime();
      return hour == 19 || (hour == 20 && minutes >= 0 && minutes <= 30);
    }
  }

  public void Say(string message)
  {
    Messages.Add(message);
    if (Messages.Count > MaxMessages)
      Messages.RemoveAt(0);
  }

  public void TryMove(Dir dir)
  {
    var delta = dir.Delta();    
    Tile next = CurrMap.TileAt(X + delta.dx, Y + delta.dy);

    if (!CurrMap.Passable(X, Y, dir))
    {
      Edge edge = CurrTile.EdgeForDir(Facing);
      string s = edge == Edge.Portcullis ? "A stout portcullis bars your way." : "Ouch! You can't go that way.";
      Say(s);
      return;
    }
    else if (next.Feature == Feature.Water && Party.HasLight() && !Party.HasBuff(Buff.Levitation))
    {
      Say("You don't want to get your boots wet.");
      return;
    }

    var (dx, dy) = dir.Delta();
    X = DungeonLevel.Wrap(X + dx);
    Y = DungeonLevel.Wrap(Y + dy);
  }
}

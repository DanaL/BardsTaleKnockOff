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

using SDL;
using static SDL.SDL3;

namespace BardsTaleKnockOff;

// Lays out and draws the whole screen, Bard's Tale style:
//
//   +-------------+          +-------------+
//   | 3D view     |          | Text panel  |
//   +-------------+          +-------------+
//   +--------------------------------------+
//   | Party roster                         |
//   +--------------------------------------+
//
// Everything is in logical pixels; SDL scales the whole screen up to the
// window by a whole-number factor.
//
// GameUI doesn't decide what goes on screen; screens (see Screens/) do, by
// calling the building blocks below.
unsafe class GameUI
{
  public const int ScreenW = 344;
  public const int ScreenH = 226;

  const int Margin = 6;
  const int Padding = 5;

  // Space between the 3D view and the text panel, reserved for status icons
  // (compass, active spells, ...).
  const int IconGap = 24;

  // Status icons are 32x32 art drawn at half size, like the double-resolution
  // view art, so five of them fit down the gap beside the 3D view.
  const int IconSize = 16;
  const int IconCount = 6;
  const int IconSpacing = ViewRenderer.ViewH / IconCount;

  static readonly SDL_Rect ViewRect = new() { x = Margin, y = Margin, w = ViewRenderer.ViewW, h = ViewRenderer.ViewH };
  static readonly SDL_Rect InfoRect = new()
  {
    x = ViewRect.x + ViewRect.w + IconGap,
    y = Margin,
    w = ScreenW - Margin - (ViewRect.x + ViewRect.w + IconGap),
    h = ViewRenderer.ViewH
  };
  static readonly SDL_Rect RosterRect = new()
  {
    x = Margin,
    y = Margin + ViewRenderer.ViewH + Margin,
    w = ScreenW - 2 * Margin,
    h = 2 * Padding + 8 * TextRenderer.BaseLineHeight - 1
  };

  static readonly Rgb Background = new(64, 64, 68);
  static readonly Rgb PanelBorder = new(110, 110, 116);
  static readonly Rgb InfoBackground = new(255, 255, 255);
  static readonly Rgb InfoText = new(0, 0, 0);
  static readonly Rgb Highlight = new(255, 242, 168);  // pale yellow: selected row
  static readonly Rgb RosterBackground = new(44, 44, 48);
  static readonly Rgb RosterHeading = new(232, 200, 120);
  static readonly Rgb RosterText = new(236, 236, 236);
  static readonly Rgb RosterDim = new(140, 140, 146);
  static readonly Rgb PictureBackground = new(20, 20, 24);
  static readonly Rgb PictureCaption = new(200, 200, 206);

  // Roster column positions, relative to the left of the roster's text area
  // (328 px wide). Widths in m5x7: a 15-letter name is ~80-90 px, "-30" 18,
  // "999/999" 40, "POSSESSED" 54, "Necromancer" 64. Measured widths include
  // a 1 px trailing blank, so a 2 px step leaves a 3 px visible gap.
  const int ColName = 11;
  const int ColAC = 98;
  const int ColHP = 118;
  const int ColMP = 160;
  const int ColConditions = 202;
  const int ColClass = 263;
  const int NameWidth = ColAC - ColName - 2;

  // The roster uses less side padding than other panels, to fit the columns.
  const int RosterPadX = 2;

  readonly SDL_Renderer* _renderer;
  readonly ViewRenderer _view;
  readonly TextRenderer _text;       // roster: one font pixel per logical pixel
  readonly TextRenderer _smallText;  // text panel: half size, to fit more in

  public GameUI(SDL_Renderer* renderer, ViewRenderer view, string fontPath)
  {
    _renderer = renderer;
    _view = view;
    _text = new TextRenderer(renderer, fontPath);
    _smallText = new TextRenderer(renderer, fontPath, scale: 0.5f);
  }

  // --- Building blocks for screens ---------------------------------------------
  //
  // Each screen draws itself by combining these. A typical screen calls
  // DrawDungeonView or DrawPicture, then DrawTextPanel, then DrawRoster.

  // Fill the whole screen with the background colour. ScreenStack calls this
  // before drawing, so screens don't need to.
  public void Clear() => FillRect(Background, new SDL_Rect { x = 0, y = 0, w = ScreenW, h = ScreenH });

  public void DrawDungeonView(GameState gs)
  {
    Frame(ViewRect);

    bool revealSecretDoors = gs.Party.Buffs.Any(b => b.Buff is Buff.Revelation or Buff.GreaterRevelation);

    if (gs.ViewRange == 0) // this will happen when the party is blind
      DrawNoBackground("It's dark!");
    else
      _view.Draw(gs, revealSecretDoors, ViewRect.x, ViewRect.y);

    if (gs.Alert >= DateTime.UtcNow)
      BorderAlert();
  }

  void BorderAlert()
  {
    SDL_SetRenderDrawBlendMode(_renderer, SDL_BlendMode.SDL_BLENDMODE_BLEND);
    var vr = ViewRect;
    RectFrame(new Rgb(0x98, 0, 2), new SDL_Rect { x = vr.x, y = vr.y, w = vr.w, h = vr.h }, 160);
    RectFrame(new Rgb(0x98, 0, 2), new SDL_Rect { x = vr.x + 1, y = vr.y + 1, w = vr.w - 2, h = vr.h - 2 }, 160);

    RectFrame(new Rgb(0x88, 0, 0), new SDL_Rect { x = vr.x + 2, y = vr.y + 2, w = vr.w - 4, h = vr.h - 4}, 110);
    RectFrame(new Rgb(0x88, 0, 0), new SDL_Rect { x = vr.x + 3, y = vr.y + 3, w = vr.w - 6, h = vr.h - 6}, 110);

    RectFrame(new Rgb(0x46, 0, 0), new SDL_Rect { x = vr.x + 4, y = vr.y + 4, w = vr.w - 8, h = vr.h - 8 }, 60);
    RectFrame(new Rgb(0x46, 0, 0), new SDL_Rect { x = vr.x + 5, y = vr.y + 5, w = vr.w - 10, h = vr.h - 10 }, 60);
    SDL_SetRenderDrawBlendMode(_renderer, SDL_BlendMode.SDL_BLENDMODE_NONE);
  }

  // Outline of a rectangle. alpha < 255 is only see-through if the renderer's
  // draw blend mode is SDL_BLENDMODE_BLEND.
  void RectFrame(Rgb colour, SDL_Rect r, byte alpha = 255)
  {
    var rect = new SDL_FRect { x = r.x, y = r.y, w = r.w, h = r.h };
    SDL_SetRenderDrawColor(_renderer, colour.R, colour.G, colour.B, alpha);
    SDL_RenderRect(_renderer, &rect);
  }

  // The column of icons between the picture and the text panel showing the
  // party's active spells/effects, top to bottom. Slot 0 is the light
  // (flame) icon.
  void DrawStatusIcons(StatusIcons icons)
  {    
    switch (icons.Light)
    {
      case Flame.Fire:
        Icon(0, "flame1.png");
        break;
      case Flame.Blue:
        Icon(0, "blueflame.png");
        break;
      case Flame.Purple:
        Icon(0, "purpleflame.png");
        break;
    }

    if (icons.Shield)
      Icon(1, "shield.png");

    if (icons.Eye)
      Icon(2, "eye.png");
      
    if (icons.Facing == Dir.North)
      Icon(3, "CompassN.png");
    else if (icons.Facing == Dir.South)
      Icon(3, "CompassS.png");
    else if (icons.Facing == Dir.East)
      Icon(3, "CompassE.png");
    else if (icons.Facing == Dir.West)
      Icon(3, "CompassW.png");

    if (icons.Carpet)
      Icon(4, "carpet.png");

    if (icons.Shoe)
      Icon(5, "shoe.png");

    void Icon(int slot, string filename)
    {
      int x = ViewRect.x + ViewRect.w + (IconGap - IconSize) / 2;
      int y = ViewRect.y + slot * IconSpacing + (IconSpacing - IconSize) / 2;
      _view.DrawIcon(filename, x, y, IconSize);
    }
  }

  // Something other than the map in the picture area (the Guild, a shop, a
  // title screen...). Until there's art for these, it's a dark panel with a
  // caption in the middle.
  public void DrawNoBackground(string caption)
  {
    Frame(ViewRect);
    FillRect(PictureBackground, ViewRect);
    DrawCaption(caption, ViewRect);
  }

  // A picture from assets/ in the picture area, with a caption along the
  // bottom like Bard's Tale's location names. Anything the image doesn't
  // cover (or transparent parts of it) shows the picture background, or the
  // dungeon view if a GameState is given (eg., monsters standing in the maze).
  public void DrawImage(string fileName, string caption, GameState? backdrop = null)
  {
    bool revealSecretDoors = backdrop is not null && backdrop.Party.Buffs.Any(b => b.Buff is Buff.Revelation or Buff.GreaterRevelation);
    Frame(ViewRect);
    if (backdrop is not null)
      _view.Draw(backdrop, revealSecretDoors, ViewRect.x, ViewRect.y);
    else
      FillRect(PictureBackground, ViewRect);
    _view.DrawImage(fileName, ViewRect.x, ViewRect.y);

    if (!string.IsNullOrEmpty(caption))
    {
      var band = new SDL_Rect { x = ViewRect.x, y = ViewRect.y + ViewRect.h - CaptionBandH, w = ViewRect.w, h = CaptionBandH };
      FillRect(PictureBackground, band);
      DrawCaption(caption, band);
    }
  }

  const int CaptionBandH = 11;

  // Caption text centred in r. Glyphs are 7 pixels tall.
  void DrawCaption(string caption, SDL_Rect r)
  {
    float x = r.x + (r.w - _text.Measure(caption)) / 2;
    float y = r.y + (r.h - 7) / 2;
    _text.Draw(caption, MathF.Round(x), MathF.Round(y), PictureCaption);
  }

  // Text in the panel to the right of the picture, word-wrapped. If there's
  // more than fits, the last lines are shown, so this works both for menus
  // (which fit) and for the message log (newest at the bottom).
  //
  // highlight is the index of a paragraph to draw on a highlighted
  // background (e.g. the selected row of a list), or -1 for none.
  public void DrawTextPanel(IEnumerable<string> paragraphs, int highlight = -1)
  {
    Frame(InfoRect);
    FillRect(InfoBackground, InfoRect);

    const int InfoPadding = 3;
    int width = InfoRect.w - 2 * InfoPadding;
    int maxLines = (int)((InfoRect.h - 2 * InfoPadding + 1) / _smallText.LineHeight);

    // Remember which paragraph each wrapped line came from, for highlighting.
    List<(string line, int index)> lines = [.. paragraphs
      .SelectMany((p, index) => _smallText.Wrap(p, width).Select(line => (line, index)))];

    int first = Math.Max(0, lines.Count - maxLines);
    float y = InfoRect.y + InfoPadding;
    for (int i = first; i < lines.Count; i++)
    {
      if (lines[i].index == highlight)
      {
        // The line's text starts at y (top of the capitals); the band covers
        // the whole line height, from half a pixel above.
        var band = new SDL_FRect { x = InfoRect.x + 1, y = y - 0.5f, w = InfoRect.w - 2, h = _smallText.LineHeight };
        SDL_SetRenderDrawColor(_renderer, Highlight.R, Highlight.G, Highlight.B, 255);
        SDL_RenderFillRect(_renderer, &band);
      }
      _smallText.Draw(lines[i].line, InfoRect.x + InfoPadding, y, InfoText);
      y += _smallText.LineHeight;
    }
  }

  // A boxed message in the middle of the screen, on top of whatever is
  // already drawn. For questions like "Really quit?".
  public void DrawPrompt(IEnumerable<string> paragraphs)
  {
    const int BoxW = 200;
    const int BoxPadding = 6;
    List<string> lines = [.. paragraphs.SelectMany(p => _text.Wrap(p, BoxW - 2 * BoxPadding))];
    int boxH = 2 * BoxPadding + lines.Count * TextRenderer.BaseLineHeight - 3;
    var box = new SDL_Rect { x = (ScreenW - BoxW) / 2, y = (ScreenH - boxH) / 2, w = BoxW, h = boxH };

    Frame(box);
    FillRect(RosterBackground, box);
    int y = box.y + BoxPadding;
    foreach (var line in lines)
    {
      _text.Draw(line, box.x + BoxPadding, y, RosterText);
      y += TextRenderer.BaseLineHeight;
    }
  }

  // The party roster along the bottom. An empty party draws the empty slots
  // (e.g. on the main menu, before there is a party).
  public void DrawRoster(GameState gs)
  {
    Frame(RosterRect);
    FillRect(RosterBackground, RosterRect);

    int left = RosterRect.x + RosterPadX;
    int y = RosterRect.y + Padding;

    _text.Draw("Character", left, y, RosterHeading);
    _text.Draw("AC", left + ColAC, y, RosterHeading);
    _text.Draw("HP", left + ColHP, y, RosterHeading);
    _text.Draw("MP", left + ColMP, y, RosterHeading);
    _text.Draw("Conditions", left + ColConditions, y, RosterHeading);
    _text.Draw("Class", left + ColClass, y, RosterHeading);
    y += TextRenderer.BaseLineHeight;

    DrawRosterLine("S)", gs.Party.Special, left, y);
    y += TextRenderer.BaseLineHeight;
    for (int i = 0; i < Party.MAX_PARTY_SIZE; i++)
    {
      DrawRosterLine($"{i + 1})", gs.Party.Members[i], left, y);
      y += TextRenderer.BaseLineHeight;
    }

    Flame light = Flame.None;
    bool softStep = false;
    bool eye = false;
    bool carpet = false;
    Dir facing = Dir.None;
    foreach (var b in gs.Party.Buffs)
    {
      switch (b.Buff)
      {
        case Buff.MageFlame:
        case Buff.Torch:
          light = Flame.Fire;
          break;
        case Buff.SteelLight:
          light = Flame.Blue;
          break;
        case Buff.Revelation:
          light = Flame.Purple;
          break;
        case Buff.SoftStep:
          softStep = true;
          break;
        case Buff.Compass:
          facing = gs.Facing;
          break;
        case Buff.Levitation:
          carpet = true;
          break;
        case Buff.AreaEnchant:
        case Buff.LocateTraps:
          eye = true;
          break;
      }
    }
    
    bool shield = false;
    foreach (var c in gs.Party.Members.OfType<Character>())
    {
      if (c.Buffs.Any(b => b.Buff == Buff.MysticCoatOfArmour || b.Buff == Buff.MysticShield))
      {
        shield = true;
        break;
      }
    }

    DrawStatusIcons(new(light, softStep, eye, facing, shield, carpet));
  }

  void DrawRosterLine(string slot, IBeing? b, int left, int y)
  {
    _text.Draw(slot, left, y, RosterDim);
    if (b is null)
      return;

    int currHP = int.Max(0, b.HP);
    _text.Draw(FitText(_text, b.Name, NameWidth), left + ColName, y, RosterText);
    _text.Draw(b.AC.ToString(), left + ColAC, y, RosterText);
    _text.Draw($"{currHP}/{b.MaxHP}", left + ColHP, y, RosterText);
    _text.Draw(b.MaxMP > 0 ? $"{b.MP}/{b.MaxMP}" : "-", left + ColMP, y, RosterText);
    _text.Draw(b.Condition, left + ColConditions, y, RosterText);
    _text.Draw(b.RoleName, left + ColClass, y, RosterText);
  }

  // Trim text from the end until it fits in width, so a long name made of
  // wide letters doesn't run into the next column.
  static string FitText(TextRenderer tr, string text, float width)
  {
    while (text.Length > 0 && tr.Measure(text) > width)
      text = text[..^1];
    return text;
  }

  void FillRect(Rgb colour, SDL_Rect r)
  {
    var rect = new SDL_FRect { x = r.x, y = r.y, w = r.w, h = r.h };
    SDL_SetRenderDrawColor(_renderer, colour.R, colour.G, colour.B, 255);
    SDL_RenderFillRect(_renderer, &rect);
  }

  // A 1-pixel border just outside a panel.
  void Frame(SDL_Rect r) =>
    FillRect(PanelBorder, new SDL_Rect { x = r.x - 1, y = r.y - 1, w = r.w + 2, h = r.h + 2 });
}

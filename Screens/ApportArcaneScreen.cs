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

namespace BardsTaleKnockOff;

class ApportArcaneScreen(App app, Action<int, int, int> onConfirm) : IScreen
{
  public bool IsOverlay => true;

  const int MAX_DIGITS = 2; 

  string _level = "";
  string _x = "";
  string _y = "";
  int _field = 0;
  string _status = "";

  public void OnEnter() => app.StartTextInput();
  public void OnExit() => app.StopTextInput();

  string CurrentValue => _field switch
  {
    0 => _level,
    1 => _x,
    _ => _y
  };

  public void OnText(string text)
  {
    foreach (char ch in text)
    {
      if (char.IsDigit(ch) && CurrentValue.Length < MAX_DIGITS)
      {
        switch (_field)
        {
          case 0: _level += ch; break;
          case 1: _x += ch; break;
          case 2: _y += ch; break;
        }
      }
    }
    _status = "";
  }

  public void OnKey(SDL_KeyboardEvent key)
  {
    switch (key.key)
    {
      case SDL_Keycode.SDLK_BACKSPACE:
        switch (_field)
        {
          case 0: if (_level.Length > 0) _level = _level[..^1]; break;
          case 1: if (_x.Length > 0) _x = _x[..^1]; break;
          case 2: if (_y.Length > 0) _y = _y[..^1]; break;
        }
        break;
      case SDL_Keycode.SDLK_TAB:
        _field = (_field + 1) % 3;
        _status = "";
        break;
      case SDL_Keycode.SDLK_RETURN:
      case SDL_Keycode.SDLK_KP_ENTER:
        if (_field < 2)
        {
          _field++;
        }
        else
        {
          Confirm();
        }
        break;
      case SDL_Keycode.SDLK_ESCAPE:
        app.Screens.Pop();
        break;
    }
  }

  void Confirm()
  {
    if (!int.TryParse(_level, out int level) || level < 0 || level > 99)
    {
      _status = "Invalid level.";
      _field = 0;
      return;
    }
    if (!int.TryParse(_x, out int x) || x < 0 || x > 21)
    {
      _status = "X must be 0-21.";
      _field = 1;
      return;
    }
    if (!int.TryParse(_y, out int y) || y < 0 || y > 21)
    {
      _status = "Y must be 0-21.";
      _field = 2;
      return;
    }

    app.Screens.Pop();
    onConfirm(level, x, y);
  }

  public void Draw(GameUI ui)
  {
    string FieldLabel(int idx, string label, string value) =>
      $"{label}: {(idx == _field ? $"{value}_" : value)}";

    List<string> lines =
    [
      "Apport Arcane",
      "",
      "Pick destination co-ordinates:",
      "",
      $"  {FieldLabel(0, "Level", _level)}",
      $"  {FieldLabel(1, "X", _x)}",
      $"  {FieldLabel(2, "Y", _y)}",
      "",
      "Tab/Enter: next field, Enter: confirm, Esc: cancel."
    ];

    if (_status.Length > 0)
      lines.AddRange(["", _status]);

    ui.DrawPrompt(lines);
  }
}

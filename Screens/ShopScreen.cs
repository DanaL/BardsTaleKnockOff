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

class PurchaseScreen(App app, Character character, List<InvSlot> inventory) : IScreen
{
  const int VISIBLE_ROWS = 20;

  bool HasFooter => _status != "" || AnyCannotUse();
  int VisibleRows => HasFooter ? VISIBLE_ROWS - 1 : VISIBLE_ROWS;

  bool AnyCannotUse() =>
    inventory.Any(s => !ItemCatalog.Item(s.Id).UseableBy.HasFlag(character.Role));

  string _status = "";
  int _cursor = 0;
  int _scrollTop = 0;

  public void OnKey(SDL_KeyboardEvent key)
  {
    switch (key.key)
    {
      case SDL_Keycode.SDLK_UP:
        MoveCursor(-1);
        break;
      case SDL_Keycode.SDLK_DOWN:
        MoveCursor(1);
        break;
      case SDL_Keycode.SDLK_RETURN:
      case SDL_Keycode.SDLK_KP_ENTER:
        CheckPurchase();
        break;
      case SDL_Keycode.SDLK_ESCAPE:
        app.Screens.Pop();
        break;  
    }    
  }

  void CheckPurchase()
  {
    InvSlot slot = inventory[_cursor];
    Item item = ItemCatalog.Item(slot.Id);
    int count = slot.Count;
    int charges = slot.Charges;
    int price = item.Value * count;
    if (item.Value > character.Gold)
    {
      _status = $"{character.Name} cannot afford that!";
      ScrollToCursor();
    }
    else if (character.InventoryFull)
    {
      _status = "Their inventory is full!";
      ScrollToCursor();
    }
    else
    {
      character.Gold -= price;
      character.AddItem(item.Id, count, charges);
      string n = item.Name.ToLower();
      if (count > 1)
        n = $"{n.Pluralize()} ({count})";
      app.Screens.Push(new PopupScreen(app, $"{character.Name} purchases the {n} for {price} gp."));

      bool defaultItem = ShoppeScreen.DefaultItems.Any(s => s.ItemId == slot.Id);
      if (!defaultItem)
      {
        inventory.Remove(slot);
        app.GameState.ShoppeInventory.Remove(slot);
        MoveCursor(_cursor >= inventory.Count ? -1 : 0);
      }
    }
  }

  void MoveCursor(int delta)
  {
    _status = "";
    _cursor = Math.Clamp(_cursor + delta, 0, inventory.Count - 1);
    ScrollToCursor();
  }

  // Scroll just enough to keep the selected row in view.
  void ScrollToCursor()
  {
    int rows = VisibleRows;
    if (_cursor < _scrollTop)
      _scrollTop = _cursor;
    else if (_cursor >= _scrollTop + rows)
      _scrollTop = _cursor - rows + 1;
    _scrollTop = Math.Clamp(_scrollTop, 0, Math.Max(0, inventory.Count - rows));
  }

  public void Draw(GameUI ui)
  {
    int highlight;
    List<string> lines = [ $"{character.Name} has {character.Gold} gold pieces.", "" ];
    
    if (!character.InventoryFull)
    {
      highlight = _cursor - _scrollTop + 2;
      int end = Math.Min(_scrollTop + VisibleRows, inventory.Count);
      for (int i = _scrollTop; i < end; i++)
      {
        InvSlot invSlot = inventory[i];
        Item item = ItemCatalog.Item(invSlot.Id);
        int price = item.Value * invSlot.Count;
        string s = item.Name;
        if (invSlot.Count > 1)
          s += $" ({invSlot.Count})";
        s += $" - ${price}";

        if (!item.UseableBy.HasFlag(character.Role)) 
          s += " *";

        lines.Add(s);
      }

      if (_status != "")
        lines.AddRange("", _status);
      else if (AnyCannotUse())
        lines.AddRange("", "* cannot use");
    }
    else
    {
      lines.Add("Your inventory is full!");
      highlight = -1;  
    }

    ui.DrawNoBackground("Ye Olde Equipment Shoppe");
    ui.DrawTextPanel(lines, highlight);
    ui.DrawRoster(app.GameState);
  }
}

class ShoppeScreen : IScreen, IInventorySelectionScreen
{
  readonly App _app;
  readonly List<InvSlot> _inventory = [];

  const int MAIN = 0;
  const int MENU = 1;
  
  int _state = MAIN;

  Character? _shopper = null;

  // The default items the shop always has in stock
  public static HashSet<(int ItemId, int Count)> DefaultItems { get; set; } = [
    (ItemCatalog.DAGGER, 1), (ItemCatalog.MACE, 1), (ItemCatalog.STAFF, 1), (ItemCatalog.SHORTSWORD, 1), (ItemCatalog.BROADSWORD, 1),
    (ItemCatalog.HALBERD, 1), (ItemCatalog.SHORTBOW, 1), (ItemCatalog.LONGBOW, 1), (ItemCatalog.ARROW, 10), (ItemCatalog.ROBES, 1),
    (ItemCatalog.LEATHER_ARMOUR, 1), (ItemCatalog.CHAIN_MAIL, 1), (ItemCatalog.SPLINT_MAIL, 1), (ItemCatalog.PLATE_ARMOUR, 1),
    (ItemCatalog.GAUNTLETS, 1), (ItemCatalog.LEATHER_GLOVES, 1), (ItemCatalog.HELM, 1), (ItemCatalog.BUCKLER, 1),
    (ItemCatalog.TOWER_SHIELD, 1), (ItemCatalog.TORCH, 1)
  ];

  public ShoppeScreen(App app)
  {
    _app = app;

    foreach (var (itemId, count) in DefaultItems)
      _inventory.Add(new(itemId, false, count));
    
    _inventory.AddRange(_app.GameState.ShoppeInventory);
  }

  public void OnKey(SDL_KeyboardEvent key)
  {
    switch (key.key)
    {
      case SDL_Keycode.SDLK_1:
      case SDL_Keycode.SDLK_2:
      case SDL_Keycode.SDLK_3:
      case SDL_Keycode.SDLK_4:
      case SDL_Keycode.SDLK_5:
      case SDL_Keycode.SDLK_6:
        var slot = (PartySlot) (key.key - SDL_Keycode.SDLK_0);
        if (_app.GameState.Party.Slot(slot) is Character c)
        {            
          _shopper = c;
          _state = MENU;
        }          
        return;
    }

    if (_state == MAIN)
    {
      switch (key.key)
      {
        case SDL_Keycode.SDLK_ESCAPE:
        case SDL_Keycode.SDLK_E:
          ExitShop();
          break;
      }
    }
    else if (_state == MENU)
    {
      switch (key.key)
      {
        case SDL_Keycode.SDLK_ESCAPE:
          _state = MAIN;
          break;
        case SDL_Keycode.SDLK_B:
          if (_shopper is not null)
            _app.Screens.Push(new PurchaseScreen(_app, _shopper, _inventory));
          break;
        case SDL_Keycode.SDLK_P:
          if (_shopper is not null)
            _app.GameState.Party.PoolGold(_shopper);
          break;
        case SDL_Keycode.SDLK_S:
          if (_shopper is not null) 
          {
            InventorySelectionOptions opt = new(_app, _shopper, "Sell which item?", true, "sell", InventoryLabel.SellPrice);
            _app.Screens.Push(new InventorySelectionScreen(opt, this) { Image = ""} );
          }
          break;
      }
    }
  }

  void ExitShop()
  {
     _app.GameState!.Facing = _app.GameState.Facing.Opposite();
    var (dx, dy) = _app.GameState.Facing.Delta();
    _app.GameState.X += dx;
    _app.GameState.Y += dy;
    _app.Screens.Pop();
  }

  public void Draw(GameUI ui)
  {
    List<string> lines = [ "Welcome to Sam's Supplies. We're here for all your adventuring needs!", "" ];

    switch (_state)
    {
      case MAIN:
        lines.AddRange( "Who is shopping?", "", "E) Exit");
        break;
      case MENU:
        if (_shopper is not null)
        {
          lines.AddRange($"{_shopper.Name} has {_shopper.Gold} gp.", "");
          lines.AddRange("B) Buy gear", "S) Sell items", "P) Pool gold");  
        }
        break;
    }
    
    ui.DrawNoBackground("Ye Olde Equipment Shoppe");
    ui.DrawTextPanel(lines);
    ui.DrawRoster(_app.GameState);
  }

  public void ItemSelected(InvSlot slot, Item item, int invIdx)
  {
    if (_shopper is null)
      return;

    if (invIdx != -1)
    {
      int sellValue = item.SellValue * slot.Count;
      string n = slot.Count == 1 ? item.Name : $"{item.Name.Pluralize()} ({slot.Count})";
      _shopper.Inventory[invIdx] = null;      
      _app.Screens.Push(new PopupScreen(_app, $"{_shopper.Name} sells {n.DefArticle()} for {sellValue} gp."));
      _shopper.Gold += sellValue;

      bool defaultItem = DefaultItems.Any(s => s.ItemId == slot.Id);
      if (!defaultItem)
      {
        _inventory.Add(slot);
        _app.GameState.ShoppeInventory.Add(slot);
      }
    }
  }

  public void AbortSelection() { }
}
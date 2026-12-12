using Godot;
using Godot.Collections;

namespace Boomeranger
{
	public partial class Keybinder : Node
    {
        // MAKE THIS PRIVATE WHEN YOU IMPLEMENT THE REBINDING SYSTEM
        public static Dictionary<string, string> _defaultKeybinds = new()
        {
            {"MV_UP", "W"},
            {"MV_DOWN", "S"},
            {"MV_LEFT", "A"},
            {"MV_RIGHT", "D"},
            {"MENU_NEXT", "E"},
            {"MENU_PREV", "Q"},
            {"MENU_SELECT", "Enter"},
            {"MENU_ZOOM_IN", "Mouse Wheel Up"},
            {"MENU_ZOOM_OUT", "Mouse Wheel Down"},
            {"MENU_UP", "W"},
            {"MENU_DOWN", "S"},
            {"MENU_LEFT", "A"},
            {"MENU_RIGHT", "D"},
            {"MENU_CANCEL", "Right Mouse Button"},
            {"MENU_RESET_POS", "Z"},
            {"QACT_1", "1"},
            {"QACT_2", "2"},
            {"QACT_3", "3"},
            {"QACT_4", "4"},
            {"INTERACT", "E"},
            {"MENU_EXIT", "X"},
            {"MENU_OPEN_PAUSE", "Escape"},
            {"MENU_OPEN_GAME", "Tab"},
            {"MV_DASH", "Space"},
            {"PROJECTILE_FIRE", "Left Mouse Button"}
        };
        
        public static Dictionary<string, string> CurrentKeybinds = new();

	}
}

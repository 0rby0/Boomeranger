using Godot;
using Godot.Collections;
using System.Text.Json;

namespace Boomeranger {
	public partial class ButtonLibrary : Node
	{
        private static Dictionary<string, string> _buttonIcons;
        public static Dictionary<string, string> ButtonIcons { get => _buttonIcons; }

        public static void ChangeInputSet(string inputSetPath)
        {
            var inputsetfile = FileAccess.Open(inputSetPath, FileAccess.ModeFlags.Read);
            string jsonString = inputsetfile.GetAsText();
            _buttonIcons = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonString);
        }

	}
}

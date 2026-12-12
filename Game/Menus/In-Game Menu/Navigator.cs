using Godot;

namespace Boomeranger
{
	public partial class Navigator : CanvasLayer
	{
		private Label _previousMenuText;
		private Label _nextMenuText;


        public override void _Ready()
		{
            _previousMenuText = GetNode<Label>("Menu Navigation/Button Hints/Previous/Text");
			_nextMenuText = GetNode<Label>("Menu Navigation/Button Hints/Next/Text");

			TextureRect previousMenuIcon = GetNode<TextureRect>("Menu Navigation/Button Hints/Previous/Key Image");
			TextureRect nextMenuIcon = GetNode<TextureRect>("Menu Navigation/Button Hints/Next/Key Image");

            previousMenuIcon.Texture = GD.Load<Texture2D>(ButtonLibrary.ButtonIcons[Keybinder._defaultKeybinds["MENU_PREV"]]);
			nextMenuIcon.Texture = GD.Load<Texture2D>(ButtonLibrary.ButtonIcons[Keybinder._defaultKeybinds["MENU_NEXT"]]);
		}

	}
}

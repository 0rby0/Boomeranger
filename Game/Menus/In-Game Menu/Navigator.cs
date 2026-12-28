using Godot;
using Godot.Collections;
using System;

namespace Boomeranger
{
	public partial class Navigator : CanvasLayer
	{
		private Label _previousMenuText;
		private Label _nextMenuText;

		private enum _tabs
		{
			Map,
			Settings,
			Goals,
			Upgrades,
			Inventory,
			Guides
		}
		private _tabs _currentTab = _tabs.Goals;
		private _tabs _previousTab;
		private _tabs _nextTab;

		private Dictionary<_tabs, string> _tabScenes = new() 
		{
			[_tabs.Map] = "res://Menus/In-Game Menu/Map/Map.tscn",
			[_tabs.Guides] = "res://Menus/In-Game Menu/Guides/Guides.tscn"
        };

        public override void _Ready()
		{
            _previousMenuText = GetNode<Label>("Menu Navigation/Navigation Buttons/Button Hints/Previous/Text");
			_nextMenuText = GetNode<Label>("Menu Navigation/Navigation Buttons/Button Hints/Next/Text");

			LoadTabs();

			UpdateButtons();
			UpdateTab();
		}

		private void LoadTabs()
		{
			// Get and clear the tab aligner
			HBoxContainer tabs = GetNode<HBoxContainer>("Menu Navigation/Navigation Buttons/Tabs");
			foreach (Node child in tabs.GetChildren())
			{
				child.QueueFree();
			}

			// Load the texture background into memory
			Texture2D backTexture = GD.Load<Texture2D>("res://Assets/UI/Buttons/Tab Back.png");

            // Load in each tab
            foreach (string tab in Enum.GetNames(typeof(_tabs)))
			{
				TextureRect back = new()
				{
					Texture = backTexture,
					CustomMinimumSize = new Vector2(145, 31),
					CustomMaximumSize = new Vector2(145, 31)
				};
				
				Label text = new()
				{
					Text = tab,
					CustomMaximumSize = back.CustomMaximumSize,
					CustomMinimumSize = back.CustomMinimumSize,
					HorizontalAlignment = HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center,
				};
				text.AddThemeColorOverride("font_color", Color.Color8(0, 0, 0));
				text.AddThemeFontSizeOverride("font_size", 18);

				back.AddChild(text);
				tabs.AddChild(back);
			}
		}

		public void UpdateButtons()
		{
            TextureRect previousMenuIcon = GetNode<TextureRect>("Menu Navigation/Navigation Buttons/Button Hints/Previous/Key Image");
            TextureRect nextMenuIcon = GetNode<TextureRect>("Menu Navigation/Navigation Buttons/Button Hints/Next/Key Image");

            previousMenuIcon.Texture = GD.Load<Texture2D>(ButtonLibrary.ButtonIcons[Keybinder._defaultKeybinds["MENU_PREV"]]);
            nextMenuIcon.Texture = GD.Load<Texture2D>(ButtonLibrary.ButtonIcons[Keybinder._defaultKeybinds["MENU_NEXT"]]);
        }

		public void UpdateTab()
        {
			// Get the tab parent and load the selected and unselected tab background
            HBoxContainer tabs = GetNode<HBoxContainer>("Menu Navigation/Navigation Buttons/Tabs");
            Texture2D unselectedTexture = GD.Load<Texture2D>("res://Assets/UI/Buttons/Tab Back.png");
            Texture2D selectedTexture = GD.Load<Texture2D>("res://Assets/UI/Buttons/Tab Back - Selected.png");

			// Go over each tab and set its background accordingly
            foreach (TextureRect tab in tabs.GetChildren())
			{
				if (tab.GetChild<Label>(0).Text == _currentTab.ToString())
				{
					tab.Texture = selectedTexture;
				}
				else
				{
					tab.Texture = unselectedTexture;
				}
			}

			// Get the next and previous tabs
			int tabMax = Enum.GetNames(typeof(_tabs)).Length - 1;
			int tabMin = 0;

            int nextTab = (int)_currentTab + 1;
			if (nextTab > tabMax)
			{
				nextTab = tabMin;
			}
			_nextTab = (_tabs)nextTab;

			int previousTab = (int)_currentTab - 1;
			if (previousTab < tabMin)
			{
				previousTab = tabMax;
			}
			_previousTab = (_tabs)previousTab;

			_previousMenuText.Text = ((_tabs)previousTab).ToString();
			_nextMenuText.Text = ((_tabs)nextTab).ToString();

			// Remove any extra menus from the overlay
			foreach (Node child in GetChildren())
			{
				if (child.Name != "Menu Navigation")
				{
					child.QueueFree();
				}
			}
			// Load and add the corresponding menu if one exists
			if (_tabScenes.ContainsKey(_currentTab))
			{
				AddChild(GD.Load<PackedScene>(_tabScenes[_currentTab]).Instantiate());
			}
		}

        public override void _Process(double delta)
        {
            base._Process(delta);

			if (Input.IsActionJustPressed("Next Menu"))
			{
				_currentTab = _nextTab;
                UpdateTab();
            }

			if (Input.IsActionJustPressed("Previous Menu"))
			{
				_currentTab = _previousTab;
				UpdateTab();
			}
        }

	}
}

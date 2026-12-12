using Godot;
using System;

namespace Boomeranger
{
	public partial class GameManager : Timer
	{
		// Create a globally accessible connection for other objects which use game tick
		public static GameManager Connection = new();
		
		// Set the TPS of the game
		[Export]
		private int ticksPerSecond = 3;

		public override void _Ready()
		{
			WaitTime = 1.0 / ticksPerSecond;
			Start();

			// Load a test map to check if things are working
			new MapLoader(map: MapConductor.ConstructMap(MapParser.Parse("res://Assets/HubWorld.json")), parent: this);

            // Load the keyboard and mouse input library
            ButtonLibrary.ChangeInputSet("res://Input Sets/Keyboard+Mouse.json");

            // Load the In-Game Menu for testing
            AddChild(GD.Load<PackedScene>("res://Menus/In-Game Menu/InGameMenu.tscn").Instantiate());

		}

		// Creates a global tick update that can be connected to by other objects
		public static event Action GlobalTick;
		public void TickUpdate()
		{
			GlobalTick?.Invoke();
		}

        public override void _Input(InputEvent @event)
        {
            base._Input(@event);
        }
	}
}

using Godot;
using System;

namespace Boomeranger
{
	public partial class GameManager : Timer
	{
		// Game state management
		public enum State
		{
			Play,
			Pause,
			Menu
		}
		private State _currentState = State.Play;
		public State CurrentState { get => _currentState; }

		private Node _menu;
		private Node _pause;

		// Create a globally accessible connection for other objects which use game tick
		public static GameManager Connection = null;
		
		// Set the TPS of the game
		[Export]
		private int ticksPerSecond = 3;

		public override void _Ready()
		{
			// Make the first instance of the game manager the global connection
			if (Connection is null) Connection = this;

			// Start the tick timer
			WaitTime = 1.0 / ticksPerSecond;
			Start();

			// Load the sprite manager
			new SpriteManager();

			// Load a test map to check if things are working
			new MapLoader(map: MapConductor.ConstructMap(MapParser.Parse("res://Assets/HubWorld.json")), parent: this);

			// Load the keyboard and mouse input library
			ButtonLibrary.ChangeInputSet("res://Input Sets/Keyboard+Mouse.json");
		}

		// Creates a global tick update that can be connected to by other objects
		public static event Action GlobalTick;
		public void TickUpdate()
		{
			GlobalTick?.Invoke();
		}

		public override void _UnhandledInput(InputEvent @event)
		{
			switch (_currentState)
			{
				case State.Play:
					if (@event.IsActionPressed("In Game Menu"))
					{
						_currentState = State.Menu;

						_menu = GD.Load<PackedScene>("res://Menus/In-Game Menu/InGameMenu.tscn").Instantiate();
                        AddChild(_menu);
                    }
					else if (@event.IsActionPressed("Pause Menu"))
					{
						_currentState = State.Pause;
					}

					break;

				case State.Pause:
					if (@event.IsActionPressed("Exit Menu"))
					{
						_currentState = State.Play;
					}

					break;

				case State.Menu:
                    if (@event.IsActionPressed("Exit Menu"))
                    {
						_menu.QueueFree();
						_currentState = State.Play;
                    }

                    break;

				default:
					GD.Print("Warning: Unknown Game State");
					break;
			}
		}

	}
}

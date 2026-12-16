using Godot;
using System;
using System.IO;

namespace Boomeranger
{
	public partial class Map : Node
	{
		// The current tile the camera is focused on
		private Vector2 _currentTile = new();
		// The amount that all of the tiles should be offset by, should give smooth movement effect
		private Vector2 _tileOffset = new();

		private float _cameraSpeed = 1.0f;

		private int _zoomLevel = 75;

		private Label _zoomLabel;
		private Label _positionLabel;

		private int _baseTileSize;

		private Node2D _mapNode;

        private PackedScene _tileObject = GD.Load<PackedScene>("res://Objects/Map Tile/Map Tile.tscn");

        public override void _Ready()
		{
			GetNode<Camera2D>("Map Camera").MakeCurrent();

			_mapNode = GetNode<Node2D>("Map Tiles");

			_zoomLabel = GetNode<Label>("Overlay/Position Information/Zoom/Zoom Text");
			_positionLabel = GetNode<Label>("Overlay/Position Information/Position");

			_baseTileSize = DisplayServer.WindowGetSize().Y / 3;
		}

		public override void _Process(double delta)
		{
			HandleMovement();
			HandleZoom();
			UpdateOSD();
		}

		private void UpdateOSD()
		{
			_zoomLabel.Text = $"{_zoomLevel}%";
			_positionLabel.Text = $"P: N/A | C: {_currentTile + (_tileOffset / 10.0f)} | M: N/A";
		}

		private void HandleZoom()
		{
			// Store the current zoom level
			int previousZoom = _zoomLevel;

			// Update the zoom level if the player has input to do so
			if (Input.IsActionJustReleased("Zoom In") & _zoomLevel < 100) _zoomLevel++;
			if (Input.IsActionJustReleased("Zoom Out") & _zoomLevel > 1) _zoomLevel--;

			// Only try to update if the player has zoomed in/out
			if (previousZoom != _zoomLevel)
			{
				// Update the size of the tiles
				float currentTileSize = _baseTileSize * ((float)_zoomLevel / 100.0f);
				
				// Recalculate the number of tiles that should be on screen
				int tilesAcross = (int)Math.Ceiling(DisplayServer.WindowGetSize().X / currentTileSize);
				int tilesUp = (int)Math.Ceiling(DisplayServer.WindowGetSize().Y / currentTileSize);

				// Delete any existing tiles
				foreach (Node child in _mapNode.GetChildren())
				{
					child.QueueFree();
                }

                // Load in a new lot of tiles
                for (int xTile = (int)Math.Ceiling(tilesAcross / -2.0m); xTile < (int)Math.Ceiling(tilesAcross / 2.0m); xTile++)
				{
					for (int yTile = (int)Math.Ceiling(tilesUp / -2.0m); yTile < (int)Math.Ceiling(tilesUp / 2.0m); yTile++)
                    {
                        // Get the tiles offset from the center tile
                        Vector2 centerOffset = new(xTile, yTile);

                        // Instantiate the stored scene
                        MapTile tileNode = (MapTile)_tileObject.Instantiate();

						// Tell the tile its current offset and size
						tileNode.CameraFocus = _currentTile;
                        tileNode.OffsetFromCenter = centerOffset;
                        tileNode.TileSize = currentTileSize;
						tileNode.PositionOffset = _tileOffset;

                        _mapNode.AddChild(tileNode);
                    }
				}

            }
		}

		private void HandleMovement()
		{
			if (Input.IsActionPressed("Menu Up"))
			{
				_tileOffset.Y += _cameraSpeed;

				if (_tileOffset.Y > 50)
				{
					_tileOffset.Y = 0;
					_currentTile.Y++;
				}
			}

			if (Input.IsActionPressed("Menu Down"))
			{
				_tileOffset.Y -= _cameraSpeed;

				if (_tileOffset.Y < -50)
				{
					_tileOffset.Y = 0;
					_currentTile.Y--;
				}
			}

			if (Input.IsActionPressed("Menu Left"))
			{
				_tileOffset.X += _cameraSpeed;

				if (_tileOffset.X > 50)
				{
					_tileOffset.X = 0;
					_currentTile.X--;
				}
			}

			if (Input.IsActionPressed("Menu Right"))
			{
				_tileOffset.X -= _cameraSpeed;

				if (_tileOffset.X < -50)
				{
					_tileOffset.X = 0;
					_currentTile.X++;
				}
			}

            // Update the position of each map tile
            foreach (MapTile child in _mapNode.GetChildren())
            {
                child.CameraFocus = _currentTile;
                child.PositionOffset = _tileOffset;
            }
        }

	}
}

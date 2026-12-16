using Godot;
using System;
using System.Collections.Generic;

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
		private float _currentTileSize;

		private Node2D _mapNode;

		private Dictionary<Vector2, string> _displayMap = MapParser.Parse("res://Assets/HubWorld.json");
        private PackedScene _tileObject = GD.Load<PackedScene>("res://Objects/Map Tile/Map Tile.tscn");

        public override void _Ready()
		{
			GetNode<Camera2D>("Map Camera").MakeCurrent();

			_mapNode = GetNode<Node2D>("Map Tiles");

			_zoomLabel = GetNode<Label>("Overlay/Position Information/Zoom/Zoom Text");
			_positionLabel = GetNode<Label>("Overlay/Position Information/Position");

			_baseTileSize = (int)Math.Ceiling(GetViewport().GetVisibleRect().Size.Y / 3);
		}

		public override void _Process(double delta)
		{
			HandleMovement(delta);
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
			if (Input.IsActionJustReleased("Zoom In") && _zoomLevel < 100) _zoomLevel++;
			if (Input.IsActionJustReleased("Zoom Out") && _zoomLevel > 1) _zoomLevel--;

			// Only try to update if the player has zoomed in/out
			if (previousZoom != _zoomLevel)
			{
				// Update the size of the tiles
				_currentTileSize = _baseTileSize * ((float)_zoomLevel / 100.0f);
				
				// Recalculate the number of tiles that should be on screen
				int tilesAcross = (int)Math.Ceiling(DisplayServer.WindowGetSize().X / _currentTileSize);
				int tilesUp = (int)Math.Ceiling(DisplayServer.WindowGetSize().Y / _currentTileSize);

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
                        tileNode.TileSize = _currentTileSize;
						tileNode.PositionOffset = _tileOffset;
						tileNode.DisplayMap = _displayMap;

                        _mapNode.AddChild(tileNode);
                    }
				}

            }
		}

		private void HandleMovement(double delta)
		{
			float tileStart = _currentTileSize / -2;
			float tileEnd = _currentTileSize / 2;


            if (Input.IsActionPressed("Menu Up"))
			{
				_tileOffset.Y += _cameraSpeed * (float)delta;

				if (_tileOffset.Y > tileStart)
				{
					_tileOffset.Y = tileEnd;
					_currentTile.Y--;
				}
			}
			else if (Input.IsActionPressed("Menu Down"))
			{
				_tileOffset.Y -= _cameraSpeed * (float)delta;

				if (_tileOffset.Y < tileEnd)
				{
					_tileOffset.Y = tileStart;
					_currentTile.Y++;
				}
			}

			if (Input.IsActionPressed("Menu Left"))
			{
				_tileOffset.X += _cameraSpeed * (float)delta;

				if (_tileOffset.X > tileStart)
				{
					_tileOffset.X = tileEnd;
					_currentTile.X--;
				}
			}
			else if (Input.IsActionPressed("Menu Right"))
			{
				_tileOffset.X -= _cameraSpeed * (float)delta;

				if (_tileOffset.X < tileEnd)
				{
					_tileOffset.X = tileStart;
					_currentTile.X++;
				}
			}

            // Update the position of each map tile
            foreach (MapTile child in _mapNode.GetChildren())
            {
				child.UpdateTile(cameraFocus: _currentTile, positionOffset: _tileOffset);
            }
        }

	}
}

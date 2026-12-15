using Godot;
using System;
using System.Collections.Generic;

namespace Boomeranger
{
	public partial class Map : Node2D
	{
		private Label _zoomLevelText;
		private Label _positionText;

		private float _baseTileSize;
		private int _zoomLevel = 75;

		private Vector2 _playerPosition;
		public Vector2 CameraPosition;
		private Vector2 _mousePosition;

		private Camera2D _mapCamera;
		private Node2D _mapTiles;

		private PackedScene _tileObject = GD.Load<PackedScene>("res://Objects/Map Tile/Map Tile.tscn");


        public override void _Ready()
        {
            _mapTiles = GetNode<Node2D>("Map Tiles");

            _baseTileSize = DisplayServer.WindowGetSize().Y / 3;
			GD.Print(_baseTileSize);

			_mapCamera = GetNode<Camera2D>("Map Camera");
			_mapCamera.MakeCurrent();

			_zoomLevelText = GetNode<Label>("Overlay/Position Information/Zoom/Zoom Text");
			_positionText = GetNode<Label>("Overlay/Position Information/Position");

			_playerPosition = GetNode<CharacterBody2D>("/root/Game Manager/Primary Player").Position;
		}

		public override void _Process(double delta)
		{
			// Handle Zoom Input
			if (Input.IsActionJustReleased("Zoom In"))
			{
				if (_zoomLevel < 100) _zoomLevel += 1;
			}

			if (Input.IsActionJustReleased("Zoom Out"))
			{
				if (_zoomLevel > 1) _zoomLevel -= 1;
			}

			// Tile Rendering Handling
			float currentTileSize = _baseTileSize * ((float)_zoomLevel / 100.0f);

			int tilesAcross = (int)Math.Ceiling(DisplayServer.WindowGetSize().X / currentTileSize);
			int tilesUp = (int)Math.Ceiling(DisplayServer.WindowGetSize().Y / currentTileSize);

			Vector2 centerTile = CameraPosition;

			int leftMostPosition = (int)Math.Ceiling(centerTile.X - (tilesAcross / 2.0));
			int rightMostPosition = (int)Math.Ceiling(centerTile.X + (tilesAcross / 2.0));
			int topMostPosition = (int)Math.Ceiling(centerTile.Y + (tilesUp / 2.0));
			int bottomMostPosition = (int)Math.Ceiling(centerTile.Y - (tilesUp / 2.0));

			//GD.Print($"Tile Size: {currentTileSize} | CamX: {centerTile.X} | CamY: {centerTile.Y} | L: {leftMostPosition} | R: {rightMostPosition} | T: {topMostPosition} | B: {bottomMostPosition}");

			// Go over the existing tiles and cull any that should be out of view
			List<Vector2> existingPositions = [];
			foreach (Node2D child in _mapTiles.GetChildren())
			{
				if (child is MapTile)
				{
					MapTile childTile = (MapTile)child;

					if (childTile.TilePosition.X < leftMostPosition ||
						childTile.TilePosition.X > rightMostPosition ||
						childTile.TilePosition.Y > topMostPosition ||
						childTile.TilePosition.Y < bottomMostPosition ||
						childTile.TileZoom != _zoomLevel)
					{
						child.QueueFree();
					}
					else
					{
						existingPositions.Add(childTile.TilePosition);
					}
				}
			}

			// Go over all tiles and find the ones that need to be created
			foreach (KeyValuePair<Vector2, string> tile in MapParser.Parse("res://Assets/HubWorld.json"))
			{
				// Check if the tile is in the cameras view
				if (tile.Key.X >= leftMostPosition &
                    tile.Key.X <= rightMostPosition &
                    tile.Key.Y <= topMostPosition &
                    tile.Key.Y >= bottomMostPosition)
				{
					// If the tile doesn't already exist, create it
					if (!existingPositions.Contains(tile.Key))
                    {
						// Instantiate the stored scene
                        MapTile tileNode = (MapTile)_tileObject.Instantiate();

                        tileNode.Texture = GD.Load<Texture2D>("res://Assets/UI/Map/Tiles/Unknown Tile.png");
                        tileNode.TilePosition = tile.Key;
                        tileNode.TileZoom = _zoomLevel;

                        Vector2 spriteSize = new Vector2(tileNode.Texture.GetImage().GetWidth(), tileNode.Texture.GetImage().GetHeight());
                        Scale = new Vector2(currentTileSize / spriteSize.X, currentTileSize / spriteSize.Y);

                        tileNode.Position = tile.Key * currentTileSize;

                        _mapTiles.AddChild(tileNode);
                    }
                }
			}

			// Info Panel Text
			_zoomLevelText.Text = $"{_zoomLevel}%";
            _positionText.Text = $"P: {_playerPosition} | C: {CameraPosition} | M: {_mousePosition}";
		}
	}
}

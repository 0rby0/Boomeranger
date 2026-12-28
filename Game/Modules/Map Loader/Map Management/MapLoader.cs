using Godot;
using System.Collections.Generic;

namespace Boomeranger
{
    /// <summary>
	/// Takes in a <paramref name="map"/> (a dictionary of positions and <typeparamref name="GridSquare"/>'s) and populates tilemaps for each layer.
    /// </summary>
    public partial class MapLoader : Node
	{
		public MapLoader(Dictionary<Vector2, GridSquare> map, Node parent) 
		{
			// Create and add a base layer
			TileMapLayer baseLayer = new()
			{
				TileSet = SpriteManager.TileSets["Desert"],
				Scale = new Vector2(75.0f, 75.0f) / 24.0f
            };
			parent.AddChild(baseLayer);

			// Create and add an overlay layer
			TileMapLayer overlayLayer = new()
			{
				TileSet = SpriteManager.TileSets["Desert"],
				Scale = new Vector2(75.0f, 75.0f) / 24.0f
			};
			parent.AddChild(overlayLayer);

			// Loop over each position in the map
			foreach (Vector2 position in map.Keys)
			{
				// Get the base and overlay tile sprite for that position
				Tiles.Tile baseTile = map[position].BaseTile;
				Tiles.Tile? overlayTile = map[position].OverlayTile;

				// Load the correct sprites into each tile coordinate
				baseLayer.SetCell((Vector2I)position, 0, (Vector2I)Tiles.TileDetails[baseTile].spritePos);
				if (overlayTile is not null)
				{
					Tiles.Tile overlayTileConfirmed = (Tiles.Tile)overlayTile;
					overlayLayer.SetCell((Vector2I)position, 0, (Vector2I)Tiles.TileDetails[overlayTileConfirmed].spritePos);
				}
            }

            CreatePlayer(parent);
		}

		// Place the player in the world at 0,0
		private void CreatePlayer(Node parent)
		{
			CharacterBody2D playerBody = (CharacterBody2D)(GD.Load<PackedScene>("res://Objects/Entity Body/EntityBody.tscn")).Instantiate();
			playerBody.Name = "Primary Player";
			BoomerangerController playerController = new BoomerangerController();
			((EntityBody)playerBody).SetController(playerController);

			parent.CallDeferred("add_child", playerBody);
			playerBody.GetNode<Camera2D>("Creature Camera").CallDeferred("make_current");
		}

	}
}

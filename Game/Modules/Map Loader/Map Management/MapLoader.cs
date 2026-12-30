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
				Scale = new Vector2(75.0f, 75.0f) / 24.0f,
				TextureFilter = CanvasItem.TextureFilterEnum.Nearest
            };
			parent.AddChild(baseLayer);

			// Create and add an overlay layer with decals
			TileMapLayer overlayLayer = new()
			{
				TileSet = SpriteManager.TileSets["Desert"],
				Scale = new Vector2(75.0f, 75.0f) / 24.0f,
                TextureFilter = CanvasItem.TextureFilterEnum.Nearest
            };
            parent.AddChild(overlayLayer);

            // A reference table for later access to the decal layers
            Dictionary<Vector2, TileMapLayer> decalLayers = new();
			// Create a new layer for each decal direction to go on
			foreach (Vector2 direction in Decals.DecalDirections.Keys)
			{
				TileMapLayer decalLayer = new()
                {
                    TileSet = SpriteManager.TileSets["Desert"],
                    Scale = new Vector2(75.0f, 75.0f) / 24.0f,
                    TextureFilter = CanvasItem.TextureFilterEnum.Nearest
                };
				decalLayers.Add(direction, decalLayer);
				parent.AddChild(decalLayer);
			}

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

                    // Assign the topmost tile type for the checks
                    Tiles.Tile tileType;
                    if (map[position].OverlayTile is not null)
                    {
                        tileType = (Tiles.Tile)map[position].OverlayTile;
                    }
                    else
                    {
                        tileType = map[position].BaseTile;
                    }

                    // Check the surrounding tiles to determine decals
                    foreach (Vector2 direction in decalLayers.Keys)
					{
						Vector2 checkDirection = position + direction;

						// Confirm that the tile exists to check
						if (map.Keys.Contains(checkDirection))
						{
							// Confirm that there is a direction for this tile type and direction
							if (Decals.DecalDirections[direction].Keys.Contains(tileType))
							{
                                // Assign the topmost checking tile type for the checks
                                Tiles.Tile checkingTileType;
                                if (map[checkDirection].OverlayTile is not null)
                                {
                                    checkingTileType = (Tiles.Tile)map[checkDirection].OverlayTile;
                                }
                                else
                                {
                                    checkingTileType = map[checkDirection].BaseTile;
                                }

                                // Apply the decal if this tile does not match the one being checked
                                if (checkingTileType != tileType)
								{
									decalLayers[direction].SetCell((Vector2I)position, 0, (Vector2I)Decals.DecalDirections[direction][tileType]);
								}
							}
						}
					}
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

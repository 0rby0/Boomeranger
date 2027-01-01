using Godot;
using Godot.Collections;

namespace Boomeranger
{
	public class Decals
	{
		public static Dictionary<Vector2, Dictionary<Tiles.Tile, Vector2>> DecalDirections = new()
		{
            // Offset to check
            // Tile Type To Apply Decal On = Position Of Sprite On Sheet

            {
				// Top Decal
				new Vector2(0, -1), new()
                {
                    [Tiles.Tile.WallTop] = new Vector2(1, 0)
                }
            },
            {
				// Bottom Decal
                new Vector2(0, 1), new()
                {
                    [Tiles.Tile.WallTop] = new Vector2(2, 0)
                }
            },
            {
				// Left Decal
				new Vector2(-1, 0), new()
                {
                    [Tiles.Tile.WallTop] = new Vector2(3, 0),
                    [Tiles.Tile.WallBase] = new Vector2(9, 0),
                    [Tiles.Tile.WallFront] = new Vector2(12, 0)
                }
            },
            {
				// Right Decal
				new Vector2(1, 0), new()
                {
                    [Tiles.Tile.WallTop] = new Vector2(4, 0),
                    [Tiles.Tile.WallBase] = new Vector2(10, 0),
                    [Tiles.Tile.WallFront] = new Vector2(13, 0)
                }
            },
            {
				// Top Left Decal
				new Vector2(-1, -1), new()
                {
                    [Tiles.Tile.WallTop] = new Vector2(8, 0)
                }
            },
            {
				// Bottom Left Decal
				new Vector2(-1, 1), new()
                {
                    [Tiles.Tile.WallTop] = new Vector2(5, 0)
                }
            },
            {
				// Top Right Decal
				new Vector2(1, -1), new()
                {
                    [Tiles.Tile.WallTop] = new Vector2(7, 0)
                }
            },
            {
				// Bottom Right Decal
				new Vector2(1, 1), new()
                {
                    [Tiles.Tile.WallTop] = new Vector2(6, 0)
                }
            }
        };
	}
}

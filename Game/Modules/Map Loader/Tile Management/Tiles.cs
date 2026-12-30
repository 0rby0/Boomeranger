// The stored information for each tile, this is then stored in a tile prefab and given to a grid square

using Godot;
using System.Collections.Generic;

namespace Boomeranger
{
	public partial class Tiles : Node
	{
		public enum Tile
		{
			Ground,
			WallBase,
			WallFront,
			WallTop
		}

		public enum Direction
		{
			Up,
			Down,
			Left,
			Right
		}

		public readonly record struct tileInfo(
			Vector2 spritePos, 
			bool walkable, 
			List<Direction> collisionDirections
		);

		private static Dictionary<Tile, tileInfo> _tileDetails = new()
		{
			[Tile.Ground] = new(
				spritePos: new Vector2(0, 0),
				walkable: true,
				collisionDirections: []
                ),

			[Tile.WallBase] = new(
				spritePos: new Vector2(11, 0),
				walkable: true,
				collisionDirections: [Direction.Down]
                ),

			[Tile.WallFront] = new(
				spritePos: new Vector2(14, 0),
                walkable: false,
				collisionDirections: [Direction.Up, Direction.Left, Direction.Right]
                ),

			[Tile.WallTop] = new(
				spritePos: new Vector2(0, 0),
				walkable: false,
				collisionDirections: []
                ),
		};

		public static Dictionary<Tile, tileInfo> TileDetails { get => _tileDetails; }

	}
}

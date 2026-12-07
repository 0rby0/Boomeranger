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

		public readonly record struct tileInfo(string spritePath, bool walkable, List<Direction> collisionDirections);

		private static Dictionary<Tile, tileInfo> _tileDetails = new()
		{
			[Tile.Ground] = new(
				spritePath: "res://Assets/Tiles/Desert/Ground/Ground.png",
				walkable: true,
				collisionDirections: []
				),

			[Tile.WallBase] = new(
				spritePath: "res://Assets/Tiles/Desert/Walls/Wall - Base.png",
				walkable: true,
				collisionDirections: [Direction.Down]
				),

			[Tile.WallFront] = new(
				spritePath: "res://Assets/Tiles/Desert/Walls/Wall - Front.png",
                walkable: false,
				collisionDirections: [Direction.Up, Direction.Left, Direction.Right]
				),

			[Tile.WallTop] = new(
				spritePath: "res://Assets/Tiles/Desert/Walls/Wall - Top.png",
				walkable: false,
				collisionDirections: []
				), 
		};

		public static Dictionary<Tile, tileInfo> TileDetails { get => _tileDetails; }

	}
}

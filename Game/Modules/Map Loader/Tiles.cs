using Godot;
using System.Collections.Generic;

namespace Boomeranger
{
	public partial class Tiles : Node
	{
		public enum Tile
		{
			Ground,
			Wall
		}

		public readonly record struct _tilePaths(string texturepath, bool canwalk);

		private static Dictionary<Tile, _tilePaths> _tileDetails = new()
		{
			[Tile.Ground] = new _tilePaths (
				texturepath: "res://Assets/Tiles/Desert/Ground/Ground.png",
				canwalk: true
				),

			[Tile.Wall] = new _tilePaths (
				texturepath: "res://Assets/Tiles/Desert/Walls/Wall.png",
                canwalk: false
                ),
		};

		public static Dictionary<Tile, _tilePaths> TileDetails { get => _tileDetails; }

	}
}

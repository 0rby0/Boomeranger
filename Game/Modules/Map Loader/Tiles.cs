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

		public readonly record struct _tilePaths(string modelpath, string texturepath);

		private static Dictionary<Tile, _tilePaths> _tileDetails = new()
		{
			[Tile.Ground] = new _tilePaths (
				modelpath: "res://Assets/Floor.glb",
				texturepath: "res://Assets/No_Texture.png"
				),

			[Tile.Wall] = new _tilePaths (
				modelpath: "res://Assets/Wall.glb",
				texturepath: "res://Assets/Wall_Texture.png"
				),
		};

		public static Dictionary<Tile, _tilePaths> TileDetails { get => _tileDetails; }

	}
}

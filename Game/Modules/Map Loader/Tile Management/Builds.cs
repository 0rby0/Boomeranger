using Godot;
using gdCol = Godot.Collections;
using sysCol = System.Collections.Generic;

namespace Boomeranger
{
	public partial class Builds : Node
	{
		public static readonly sysCol.Dictionary<string, Build> Sets = new()
		{
			["Wall"] = new Build(
				baseTile: Tiles.Tile.WallBase,
				extensions: new()
				{
					[new Vector2(0, -1)] = Tiles.Tile.WallFront,
					[new Vector2(0, -2)] = Tiles.Tile.WallTop
				}
			),

			["Ground"] = new Build(
				baseTile: Tiles.Tile.Ground,
				extensions: new()
			)
		};
	}

	public class Build
	{
		public readonly Tiles.Tile BaseTile;
		public readonly gdCol.Dictionary<Vector2, Tiles.Tile> Extensions = [];

		public Build(Tiles.Tile baseTile, gdCol.Dictionary<Vector2, Tiles.Tile> extensions)
		{
			BaseTile = baseTile;
			Extensions = extensions;
		}
	}
}

using Godot;

namespace Boomeranger
{
	public partial class GridSquare : Node
	{
		public Tiles.Tile BaseTile;
		public Tiles.Tile? OverlayTile = null;
	}
}

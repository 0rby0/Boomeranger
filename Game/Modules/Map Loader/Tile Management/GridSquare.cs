using Godot;

namespace Boomeranger
{
	/// <summary>
	/// Stores the base and overlay tile entries from the <typeparamref name="Tile"/> enum.
	/// </summary>
	public partial class GridSquare : Node
	{
		public Tiles.Tile BaseTile;
		public Tiles.Tile? OverlayTile = null;
	}
}

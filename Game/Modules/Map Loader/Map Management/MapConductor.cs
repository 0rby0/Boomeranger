// This class uses the raw build grid from the parser and figures out what each tile should display

using Godot;
using gdCol = Godot.Collections;
using sysCol = System.Collections.Generic;

namespace Boomeranger
{
	public partial class MapConductor : Node
	{
		public static sysCol.Dictionary<Vector2, GridSquare> ConstructMap(sysCol.Dictionary<Vector2, string> rawMap)
		{
			// The map of grid squares to be returned
			sysCol.Dictionary<Vector2, GridSquare> map = [];
			// The list of all of the extensions to be sorted out in a second pass through
			gdCol.Dictionary<Vector2, Tiles.Tile> extensions = [];

			// Pass 1 - Base tiles and saving extensions
			foreach (Vector2 position in rawMap.Keys)
			{
				// Create a new grid square at the given position
				map.Add(position, new());

				// Get the build that is on the given tile, load its base and save its extensions
				Build currentBuild = Builds.Sets[rawMap[position]];
				map[position].BaseTile = currentBuild.BaseTile;
				
				foreach (sysCol.KeyValuePair<Vector2, Tiles.Tile> extension in currentBuild.Extensions)
				{
					extensions[position + extension.Key] = extension.Value;
				}
			}

			// Pass 2 - Placing missing extension tiles and adding extension overlays
			foreach (sysCol.KeyValuePair<Vector2, Tiles.Tile> extension in extensions)
			{
				// Create the grid square if it doesn't already exist and give it the extension sprite as the base
				if (!map.Keys.Contains(extension.Key))
				{
					map.Add(extension.Key, new());
					map[extension.Key].BaseTile = extension.Value;
				}
				// Overwise, set the tile to the overlay
				else
				{
					map[extension.Key].OverlayTile = extension.Value;
				}
			}

			return map;
		}
	}
}
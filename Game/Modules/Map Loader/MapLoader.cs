// This class takes in a map (dictionary of positions and tiles) and creates each tile.

using Godot;
using System;
using System.Collections.Generic;

namespace Boomeranger
{
	public partial class MapLoader : Node
	{
		public MapLoader(Dictionary<Vector2, Tiles.Tile> map, Node parent) 
		{
			foreach (Vector2 position in map.Keys)
			{
				MeshInstance3D tile = (MeshInstance3D)((PackedScene)GD.Load("res://Objects/Tile/Tile.tscn")).Instantiate();

				tile.Position = new Vector3(position.X, -1, position.Y);
				tile.Mesh = GD.Load<Mesh>(Tiles.TileDetails[map[position]].modelpath);

				// Load the tiles texture into the game and assign it
                StandardMaterial3D material = new StandardMaterial3D
                {
                    AlbedoTexture = GD.Load<Texture2D>(Tiles.TileDetails[map[position]].texturepath)
                };

                tile.SetSurfaceOverrideMaterial(0, material);

                // Scale the tile to always fit in the grid
                // Get the starting size
                Vector3 tileBaseSize = tile.GetAabb().Size;

				// Get the larger length between x and z, ignore y since that doesn't need to conform
				float longestSide = Math.Max(tileBaseSize.X, tileBaseSize.Z);

				// Get the ratio difference between the current largest length and 1
				float sizeDiff = 1 / longestSide;

				// Only scale down
				if (sizeDiff < 1)
				{
					// Multiply all sides by the ratio to scale down to the correct grid size
					tile.Scale = new Vector3(sizeDiff, sizeDiff, sizeDiff);
				}

				parent.CallDeferred("add_child", tile);
			}

			// Place the player in the world at 0,0
			CharacterBody3D creature = (CharacterBody3D)(GD.Load<PackedScene>("res://Objects/Bodies/Creature Body/CreatureBody.tscn")).Instantiate();
			BoomerangerController playerController = new BoomerangerController();
			((CreatureBody)creature).SetController(playerController);
			parent.CallDeferred("add_child", creature);
			creature.GetNode<Camera3D>("Creature Camera").MakeCurrent();
		}

	}
}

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
				Sprite2D tile = (Sprite2D)((PackedScene)GD.Load("res://Objects/Tile/Tile.tscn")).Instantiate();

				tile.Position = new Vector2(position.X * 75, position.Y * 75);
				tile.Texture = GD.Load<Texture2D>(Tiles.TileDetails[map[position]].texturepath);
                tile.Scale = new Vector2(75.0f / tile.Texture.GetWidth(), 75.0f / tile.Texture.GetHeight());

				tile.GetNode<CollisionShape2D>("Hitbox/Shape").Disabled = Tiles.TileDetails[map[position]].canwalk;

                parent.CallDeferred("add_child", tile);
			}

			// Place the player in the world at 0,0
			CharacterBody2D creature = (CharacterBody2D)(GD.Load<PackedScene>("res://Objects/Bodies/Creature Body/CreatureBody.tscn")).Instantiate();
			BoomerangerController playerController = new BoomerangerController();
			((CreatureBody)creature).SetController(playerController);

			Sprite2D sprite = creature.GetNode<Sprite2D>("TEMP Sprite");
			sprite.Texture = GD.Load<Texture2D>("res://Assets/Boomeranger - Clothed.png");
			sprite.Scale = new Vector2(75.0f / sprite.Texture.GetWidth(), 75.0f / sprite.Texture.GetHeight());
            
			parent.CallDeferred("add_child", creature);
			creature.GetNode<Camera2D>("Creature Camera").CallDeferred("make_current");
		}

	}
}

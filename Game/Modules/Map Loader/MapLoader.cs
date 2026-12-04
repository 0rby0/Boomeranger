// This class takes in a map (dictionary of positions and tiles) and creates each tile.

using Godot;
using System.Collections.Generic;

namespace Boomeranger
{
	public partial class MapLoader : Node
	{
		public MapLoader(Dictionary<Vector2, Tiles.Tile> map, Node parent) 
		{
            Node2D mapNode = new Node2D
            {
                Name = "Map"
            };
            parent.CallDeferred("add_child", mapNode);

			foreach (Vector2 position in map.Keys)
			{
				Sprite2D tile = (Sprite2D)((PackedScene)GD.Load("res://Objects/Tile/Tile.tscn")).Instantiate();

				tile.Position = new Vector2(position.X * 75, position.Y * 75);
				tile.Texture = GD.Load<Texture2D>(Tiles.TileDetails[map[position]].texturepath);
                tile.Scale = new Vector2(75.0f / tile.Texture.GetWidth(), 75.0f / tile.Texture.GetHeight());

				// Get the hitbox shape
				StaticBody2D hitbox = tile.GetNode<StaticBody2D>("Hitbox");
                CollisionShape2D hitboxShape = hitbox.GetNode<CollisionShape2D>("Shape");

				// Make walkable tiles walkable
				hitboxShape.Disabled = Tiles.TileDetails[map[position]].canwalk;

				// Set the collision layers and masks
				Collision.SetCollisionLayer(hitbox, [Collision.Layer.Obstacle]);
				Collision.SetCollisionMask(hitbox, [Collision.Layer.Player, Collision.Layer.Creature, Collision.Layer.Projectile]);

				// Create and assign a new shape
				RectangleShape2D shape = (RectangleShape2D)hitboxShape.Shape;
				shape.Size = new Vector2(tile.Texture.GetWidth(), tile.Texture.GetHeight());

                mapNode.CallDeferred("add_child", tile);
			}

			// Place the player in the world at 0,0
			CharacterBody2D creature = (CharacterBody2D)(GD.Load<PackedScene>("res://Objects/Bodies/CreatureBody.tscn")).Instantiate();
			BoomerangerController playerController = new BoomerangerController();
			((CreatureBody)creature).SetController(playerController);

            Sprite2D sprite = creature.GetNode<Sprite2D>("TEMP Sprite");
            sprite.Texture = GD.Load<Texture2D>("res://Assets/Boomeranger - Clothed.png");
            
			parent.CallDeferred("add_child", creature);
			creature.GetNode<Camera2D>("Creature Camera").CallDeferred("make_current");
		}

	}
}

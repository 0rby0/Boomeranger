// This class takes in a map (dictionary of positions and tiles) and creates each tile.

using Godot;
using System.Collections.Generic;

namespace Boomeranger
{
	public partial class MapLoader : Node
	{
		public MapLoader(Dictionary<Vector2, Tiles.Tile> map, Node parent) 
		{
			// Create a parent node for the map tiles to live under
            Node2D mapNode = new Node2D { Name = "Map" };
            parent.CallDeferred("add_child", mapNode);

			// Load each tile from the map
			foreach (Vector2 position in map.Keys)
			{
				AnimatedSprite2D tile = (AnimatedSprite2D)((PackedScene)GD.Load("res://Objects/Tile/Tile.tscn")).Instantiate();

				tile.Position = new Vector2(position.X * 75, position.Y * 75);

				// Create and set the tile sprite
				SpriteFrames tileSprite = new();
				tileSprite.AddFrame("default", GD.Load<Texture2D>(Tiles.TileDetails[map[position]].texturepath));
                tile.SpriteFrames = tileSprite;

				tile.Scale = new Vector2(75.0f / tileSprite.GetFrameTexture("default", 0).GetWidth(), 75.0f / tileSprite.GetFrameTexture("default", 0).GetHeight());
				
				// Get the hitbox and hitbox shape
				StaticBody2D hitbox = tile.GetNode<StaticBody2D>("Hitbox");
                CollisionShape2D hitboxShape = hitbox.GetNode<CollisionShape2D>("Shape");

				// Make walkable tiles walkable
				hitboxShape.Disabled = Tiles.TileDetails[map[position]].canwalk;

				// Set the collision layers and masks
				Collision.SetCollisionLayer(hitbox, [Collision.Layer.Obstacle]);
				Collision.SetCollisionMask(hitbox, [Collision.Layer.Player, Collision.Layer.Creature, Collision.Layer.Projectile]);

                // Create and assign a new shape
                RectangleShape2D shape = new()
                {
                    Size = new Vector2(tileSprite.GetFrameTexture("default", 0).GetWidth(), tileSprite.GetFrameTexture("default", 0).GetHeight())
                };
                hitboxShape.Shape = shape;

                mapNode.CallDeferred("add_child", tile);
			}

			// Place the player in the world at 0,0
			CharacterBody2D playerBody = (CharacterBody2D)(GD.Load<PackedScene>("res://Objects/Bodies/CreatureBody.tscn")).Instantiate();
			BoomerangerController playerController = new BoomerangerController();
			((CreatureBody)playerBody).SetController(playerController);

			parent.CallDeferred("add_child", playerBody);
			playerBody.GetNode<Camera2D>("Creature Camera").CallDeferred("make_current");
		}

	}
}

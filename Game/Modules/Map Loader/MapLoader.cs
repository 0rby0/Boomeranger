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

				// Create and set the tile sprite
				SpriteFrames tileSprite = new();
				tileSprite.AddFrame("default", GD.Load<Texture2D>(Tiles.TileDetails[map[position]].texturepath));
                tile.SpriteFrames = tileSprite;


				// Scale the tile to fit the grid
				float spriteWidth = tileSprite.GetFrameTexture("default", 0).GetWidth();
				float spriteHeight = tileSprite.GetFrameTexture("default", 0).GetHeight();

                float scaleRatio = spriteWidth / spriteHeight;

                tile.Scale = new Vector2(75.0f / spriteWidth, (75.0f / spriteHeight) / scaleRatio);


				// Place the tile with offset for oversized sprites
				float tileXOffset = ((spriteWidth * tile.Scale.X) - 75.0f) / 2;
				float tileYOffset = ((spriteHeight * tile.Scale.Y) - 75.0f) / 2;

                tile.Position = new Vector2((position.X * 75.0f) - tileXOffset, (position.Y * 75) - tileYOffset);


                // Get the hitbox and hitbox shape
                StaticBody2D hitbox = tile.GetNode<StaticBody2D>("Hitbox");
                CollisionShape2D hitboxShape = hitbox.GetNode<CollisionShape2D>("Shape");

                // Create and assign a new shape
                RectangleShape2D shape = new()
                {
                    Size = new Vector2(spriteWidth, spriteHeight)
                };
                hitboxShape.Shape = shape;

                // Make walkable tiles walkable and offset the hitbox shape
                hitboxShape.Disabled = Tiles.TileDetails[map[position]].canwalk;
				//hitboxShape.Position = new Vector2(tileXOffset, tileYOffset);

				// Set the collision layers and masks
				Collision.SetCollisionLayer(hitbox, [Collision.Layer.Obstacle]);
				Collision.SetCollisionMask(hitbox, [Collision.Layer.Player, Collision.Layer.Creature, Collision.Layer.Projectile]);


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

// This class takes in a map (dictionary of positions and tiles) and creates each tile.

using Godot;
using System.Collections.Generic;

namespace Boomeranger
{
	public partial class MapLoader : Node
	{
		public MapLoader(Dictionary<Vector2, GridSquare> map, Node parent) 
		{
			// Create a parent node for the map tiles to live under
			Node2D mapNode = new();
			parent.CallDeferred("add_child", mapNode);

			// Load the tile object with the top and front parts to be used later
			PackedScene loadedTile = (PackedScene)GD.Load("res://Objects/Tile/Tile.tscn");

			// Load each tile from the map
			foreach (Vector2 position in map.Keys)
			{
				Tiles.Tile baseTile = map[position].BaseTile;
				Tiles.Tile? overlayTile = map[position].OverlayTile;

				// Instantiate a new copy of the tile scene
				AnimatedSprite2D tile = (AnimatedSprite2D)loadedTile.Instantiate();
				
				// Create and set the tile sprite
				SpriteFrames tileSprite = new();
				tileSprite.AddFrame("default", GD.Load<Texture2D>(Tiles.TileDetails[baseTile].spritePath));
				tile.SpriteFrames = tileSprite;

				// Add the overlay tile if applicable
				if (overlayTile is not null)
				{
					AnimatedSprite2D overlaySprite = tile.GetNode<AnimatedSprite2D>("Overlay Sprite");

					// Create and set the tile sprite
                    SpriteFrames overlayTileSprite = new();
                    overlayTileSprite.AddFrame("default", GD.Load<Texture2D>(Tiles.TileDetails[(Tiles.Tile)overlayTile].spritePath));
                    overlaySprite.SpriteFrames = overlayTileSprite;
                }
				
				// Scale the tile to fit the grid
				float spriteWidth = tileSprite.GetFrameTexture("default", 0).GetWidth();
				float spriteHeight = tileSprite.GetFrameTexture("default", 0).GetHeight();

				tile.Scale = new Vector2(75.0f / spriteWidth, 75.0f / spriteHeight);
				
				// Get the hitbox and hitbox shape
				StaticBody2D topHitbox = tile.GetNode<StaticBody2D>("Hitbox");
				CollisionShape2D topHitboxShape = topHitbox.GetNode<CollisionShape2D>("Shape");

				// Create and assign a new shape
				topHitboxShape.Shape = new RectangleShape2D() { Size = new Vector2(spriteWidth, spriteHeight) };

                // Set tile walkability based on the topmost tile
                if (overlayTile is not null)
				{
                    topHitboxShape.Disabled = Tiles.TileDetails[(Tiles.Tile)overlayTile].walkable;
				}
				else
                {
                    topHitboxShape.Disabled = Tiles.TileDetails[baseTile].walkable;
                }

				// Set the collision layers and masks
				Collision.SetCollisionLayer(topHitbox, [Collision.Layer.Obstacle]);
				Collision.SetCollisionMask(topHitbox, [Collision.Layer.Player, Collision.Layer.Creature, Collision.Layer.Projectile]);

				// Place the tile
				tile.Position = new Vector2(position.X * 75.0f, position.Y * 75);

				mapNode.AddChild(tile);
			}

			CreatePlayer(parent);
		}

		// Place the player in the world at 0,0
		private void CreatePlayer(Node parent)
		{
			CharacterBody2D playerBody = (CharacterBody2D)(GD.Load<PackedScene>("res://Objects/Bodies/CreatureBody.tscn")).Instantiate();
			playerBody.Name = "Primary Player";
			BoomerangerController playerController = new BoomerangerController();
			((CreatureBody)playerBody).SetController(playerController);

			parent.CallDeferred("add_child", playerBody);
			playerBody.GetNode<Camera2D>("Creature Camera").CallDeferred("make_current");
		}

	}
}

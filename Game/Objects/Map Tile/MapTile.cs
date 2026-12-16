using Godot;
using System.Collections.Generic;

namespace Boomeranger
{
	public partial class MapTile : Sprite2D
	{
		public Vector2 CameraFocus;

		public Vector2 OffsetFromCenter;
		public float TileSize;
		public Vector2 PositionOffset;

		public Dictionary<Vector2, string> DisplayMap;

		public void UpdateTile(Vector2 cameraFocus, Vector2 positionOffset)
		{
			PositionOffset = positionOffset;
			CameraFocus = cameraFocus;

			Position = (OffsetFromCenter * TileSize) + PositionOffset;

			if (DisplayMap.TryGetValue(CameraFocus + OffsetFromCenter, out string value1))
			{
				string tileTexture = "";
				switch (value1)
				{
					case "Ground":
						tileTexture = "res://Assets/UI/Map/Tiles/Desert Ground.png";
						break;

					case "Wall":
						tileTexture = "res://Assets/UI/Map/Tiles/Desert Wall.png";
						break;

					default:
						tileTexture = "res://Assets/UI/Map/Tiles/Unknown Tile.png";
						break;
				}
				Texture = GD.Load<Texture2D>(tileTexture);
			}
			else
			{
				Texture = GD.Load<Texture2D>("res://Assets/UI/Map/Tiles/Unknown Tile.png");
            }

			Vector2 spriteSize = Texture.GetSize();
            Scale = new Vector2(TileSize / spriteSize.X, TileSize / spriteSize.Y);

        }
    }
}

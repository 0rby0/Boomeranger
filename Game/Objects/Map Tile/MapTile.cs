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

        public Dictionary<Vector2, string> DisplayMap = MapParser.Parse("res://Assets/HubWorld.json");

        public override void _Process(double delta)
        {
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

            Vector2 spriteSize = new Vector2(Texture.GetImage().GetWidth(), Texture.GetImage().GetHeight());
            Scale = new Vector2(TileSize / spriteSize.X, TileSize / spriteSize.Y);

            Position = (OffsetFromCenter * TileSize) + PositionOffset;
        }
    }
}

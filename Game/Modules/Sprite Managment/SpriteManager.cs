using Godot;
using System.Collections.Generic;
using System.IO;

namespace Boomeranger
{
	/// <summary>
	/// A helper class to centralise loading files and getting textures from preloaded spritesheets.
	/// </summary>
	public class SpriteManager
	{
		// A global reference to the class
		public static SpriteManager Access;

		// The dictionary storing the loaded tilesets and a string reference to get the file
		public static Dictionary<string, TileSet> TileSets = [];

		// The size of the tiles in pixels, this is the same for x and y
		private static int _tileSizePixels = 24;

		// Initialise the SpriteManager
		public SpriteManager()
		{
			// Ensure there is only one true instance of the SpriteManager when possible
			if (Access == null) Access = this;

			// Get all of the files from the tileset folder, pull out the png's and load them into the tileset dictionary
			IEnumerable<string> tilesetFiles = Directory.EnumerateFiles("Assets/Tilesets");
			foreach (string file in tilesetFiles)
			{
				if (file.EndsWith(".png"))
				{
					// Load the image into an atlas
					TileSetAtlasSource atlas = new()
					{
						Texture = GD.Load<Texture2D>("res://" + file.Replace("\\", "/")),
						TextureRegionSize = new Vector2I(_tileSizePixels, _tileSizePixels),
						Margins = new Vector2I(4, 4),
						Separation = new Vector2I(1, 1)
					};

					// Prepare the tiles from the atlas
					Vector2I atlasSize = atlas.GetAtlasGridSize();
					for (int y = 0; y < atlasSize.Y; y++)
					{
                        for (int x = 0; x < atlasSize.X; x++)
                        {
							atlas.CreateTile(new Vector2I(x, y), new Vector2I(1, 1));
                        }
                    }

					// Put the atlas into a tileset
					TileSet tileset = new()
					{
						TileSize = new Vector2I(_tileSizePixels, _tileSizePixels)
					};
					tileset.AddSource(atlas);

					// Create a dictionary entry for the tileset
					TileSets.Add(
						file.Replace("Assets/Tilesets\\", "").GetBaseName(),
						tileset
					);
				}
			}
		}

	}
}

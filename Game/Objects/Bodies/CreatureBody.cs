using Godot;

namespace Boomeranger
{
	public partial class CreatureBody : CharacterBody2D
	{
		private bool _isAssigned = false;
		private float _scaleFactor = 75.0f;

        public override void _Ready()
        {
            Sprite2D mainSprite = GetNode<Sprite2D>("Sprite");

			RectangleShape2D shape = new RectangleShape2D();
			GetNode<CollisionShape2D>("Hitbox").Shape = shape;

			// Handle scaling if the main sprite is the only sprite
			if (mainSprite.Texture != null)
			{
				float longestScale = _scaleFactor / (Mathf.Max(mainSprite.Texture.GetWidth(), mainSprite.Texture.GetHeight()));
				mainSprite.Scale = new Vector2(longestScale, longestScale);

				shape.Size = new Vector2(mainSprite.Texture.GetWidth() * mainSprite.Scale.X, mainSprite.Texture.GetHeight() * mainSprite.Scale.Y);
			}
			else
			{
				Vector2 totalScale = new Vector2();

				foreach (Node2D child in mainSprite.GetChildren())
				{
					if (child is Sprite2D)
                    {
						if (((Sprite2D)child).Texture is not null)
						{
							totalScale.Y += ((Sprite2D)child).Texture.GetHeight();

							if (totalScale.X < ((Sprite2D)child).Texture.GetWidth())
							{
								totalScale.X = ((Sprite2D)child).Texture.GetWidth();
							}
						}
                    }
					
					if (child is AnimatedSprite2D)
					{
						Texture2D initFrame = ((AnimatedSprite2D)child).SpriteFrames.GetFrameTexture("Idle", 0);

                        if (initFrame is not null)
                        {
                            totalScale.Y += initFrame.GetHeight();

                            if (totalScale.X < initFrame.GetWidth())
                            {
                                totalScale.X = (initFrame.GetWidth());
                            }
                        }
					}
				}

                float longestScale = _scaleFactor / (Mathf.Max(totalScale.X, totalScale.Y));
                mainSprite.Scale = new Vector2(longestScale, longestScale);

                shape.Size = new Vector2(totalScale.X * mainSprite.Scale.X, totalScale.Y * mainSprite.Scale.Y);
				GD.Print(totalScale.X, " | ", mainSprite.Scale.X, " | ", totalScale.Y, " | ", mainSprite.Scale.Y, " | ", shape.Size);
            }
        }

        public void SetController(ControllerBase controller, float entityScale = 75.0f)
		{
			if (!_isAssigned)
			{
				CallDeferred("add_child", controller);
				controller.Body = this;
				_isAssigned = true;
				_scaleFactor = entityScale;
			}
			else
			{
				GD.Print("Controller already assigned");
			}
		}

	}
}
using Godot;
using System.Linq;

namespace Boomeranger
{
	public partial class CreatureBody : CharacterBody2D
	{
		private bool _isAssigned = false;
		private float _scaleFactor = 75.0f;

		public override void _Ready()
		{
			AnimatedSprite2D mainSprite = GetNode<AnimatedSprite2D>("Sprite");

			RectangleShape2D shape = new RectangleShape2D();
			GetNode<CollisionShape2D>("Hitbox").Shape = shape;
			
			// Handle scaling if the main sprite is the only sprite
			Texture2D sprite = mainSprite.SpriteFrames.GetFrameTexture("default", 0);
			if (sprite != null)
			{
				float longestScale = _scaleFactor / (Mathf.Max(sprite.GetWidth(), sprite.GetHeight()));
				mainSprite.Scale = new Vector2(longestScale, longestScale);

				shape.Size = new Vector2(sprite.GetWidth() * mainSprite.Scale.X, sprite.GetHeight() * mainSprite.Scale.Y);
			}
			else
			{
				Vector2 totalScale = new Vector2();

				foreach (Node2D child in mainSprite.GetChildren())
				{
					if (child is AnimatedSprite2D)
					{
						AnimatedSprite2D animChild = (AnimatedSprite2D)child;

						if (animChild.SpriteFrames is not null)
						{
							string animation = "Idle";
							if (!animChild.SpriteFrames.GetAnimationNames().Contains(animation))
							{
								animation = "default";
							}

							Texture2D initFrame = (animChild.SpriteFrames.GetFrameTexture(animation, 0));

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
				}

				float longestScale = _scaleFactor / (Mathf.Max(totalScale.X, totalScale.Y));
				mainSprite.Scale = new Vector2(longestScale, longestScale);

				shape.Size = new Vector2(totalScale.X * mainSprite.Scale.X, totalScale.Y * mainSprite.Scale.Y);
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
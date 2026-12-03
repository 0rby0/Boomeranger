using Godot;

namespace Boomeranger
{
	public partial class CreatureBody : CharacterBody2D
	{
		private bool _isAssigned = false;
		private float _scaleFactor = 75.0f;

        public override void _Ready()
        {
            Sprite2D sprite = GetNode<Sprite2D>("TEMP Sprite");
			RectangleShape2D shape = new RectangleShape2D();
			GetNode<CollisionShape2D>("Hitbox").Shape = shape;

			float longestScale = _scaleFactor / (Mathf.Max(sprite.Texture.GetWidth(), sprite.Texture.GetHeight()));
            sprite.Scale = new Vector2(longestScale, longestScale);

			shape.Size = new Vector2(sprite.Texture.GetWidth() * sprite.Scale.X, sprite.Texture.GetHeight() * sprite.Scale.Y);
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
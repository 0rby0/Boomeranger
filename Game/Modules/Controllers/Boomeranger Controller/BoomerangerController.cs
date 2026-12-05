using Godot;

namespace Boomeranger
{
	public partial class BoomerangerController : ControllerBase
	{
		// Player Health Variables
		private int _maxHealth = 10;
		private int _currentHealth = 10;

		public int HealthStat { get => _maxHealth; set => _maxHealth = value; }


		// Player Defence Variables
		private int _defence = 0;

		public int DefenceStat { get => _defence; set => _defence = value; }


		// Player Technique Variables
		private int _technique = 0;

		public int TechniqueStat { get => _technique; set => _technique = value; }


		// Player Strength Variables
		private int _strength = 0;

		public int StrengthStat { get => _strength; set => _strength = value; }

		private AnimatedSprite2D _legs;

		private Marker2D _aimer;
		private Marker2D _hand;
		public override void _Ready()
		{
			// Set up sprite parts
			Sprite2D sprite = _body.GetNode<Sprite2D>("Sprite");

			// Create the animated legs
			AnimatedSprite2D legSprite = new()
			{
				Position = new Vector2(0.0f, 260.0f)
			};

			SpriteFrames legAnimations = new();

			legAnimations.AddAnimation("Idle");
			legAnimations.AddFrame("Idle", GD.Load<Texture2D>("res://Assets/Entities/Boomeranger/Legs/Khaki Shorts/Khaki Shorts - Standing.png"));

			legAnimations.AddAnimation("Walk");
            legAnimations.AddFrame("Walk", GD.Load<Texture2D>("res://Assets/Entities/Boomeranger/Legs/Khaki Shorts/Khaki Shorts - Right Foot.png"));
			legAnimations.AddFrame("Walk", GD.Load<Texture2D>("res://Assets/Entities/Boomeranger/Legs/Khaki Shorts/Khaki Shorts - Standing.png"));
            legAnimations.AddFrame("Walk", GD.Load<Texture2D>("res://Assets/Entities/Boomeranger/Legs/Khaki Shorts/Khaki Shorts - Left Foot.png"));
            legAnimations.AddFrame("Walk", GD.Load<Texture2D>("res://Assets/Entities/Boomeranger/Legs/Khaki Shorts/Khaki Shorts - Standing.png"));

            legSprite.SpriteFrames = legAnimations;
			legSprite.Animation = "Idle";
			legSprite.Autoplay = "Idle";

			_legs = legSprite;
			sprite.AddChild(legSprite);

			Sprite2D backSprite = new()
			{
				Position = new Vector2(0.0f, 30.0f)
			};
			sprite.AddChild(backSprite);

			Sprite2D torsoSprite = new()
			{
				Position = new Vector2(0.0f, 30.0f),
				Texture = GD.Load<Texture2D>("res://Assets/Entities/Boomeranger/Torsos/Masc/T-Shirt/Red/Red T-Shirt.png")
			};
			sprite.AddChild(torsoSprite);

			Sprite2D headSprite = new()
			{
				Position = new Vector2(0.0f, -220.0f),
				Texture = GD.Load<Texture2D>("res://Assets/Entities/Boomeranger/Heads/Bald/Bald.png")
			};
			sprite.AddChild(headSprite);


			// Set the collision layer
			Collision.SetCollisionLayer(_body, [Collision.Layer.Player]);
			Collision.SetCollisionMask(_body, [Collision.Layer.Creature, Collision.Layer.Obstacle]);


			// Create the aiming component
			_aimer = new Marker2D();
			_body.CallDeferred("add_child", _aimer);

			_hand = new Marker2D
			{
				Position = new Vector2(50, 0)
			};
			_aimer.CallDeferred("add_child", _hand);

			Sprite2D _sprite = new Sprite2D
			{
				Texture = GD.Load<Texture2D>("res://Assets/Entities/Projectiles/Boomerangs/Concept Boomerang - Held.png")
			};

			_sprite.Scale = new Vector2(30.0f / _sprite.Texture.GetWidth(), 30.0f / _sprite.Texture.GetHeight());

			_hand.CallDeferred("add_child", _sprite);
		}

		// Player Input Handling
		private float _speed = 1.0f;
		public override void _Process(double delta)
		{
			bool walking = false;

			// Fire a boomerang
			if (Input.IsActionJustPressed("Fire Projectile"))
			{
				// Load a blank creature body
				CreatureBody boomerang = (CreatureBody)GD.Load<PackedScene>("res://Objects/Bodies/CreatureBody.tscn").Instantiate();

				// Set it's sprite to the boomerang
				Sprite2D sprite = boomerang.GetNode<Sprite2D>("Sprite");
				sprite.Texture = GD.Load<Texture2D>("res://Assets/Entities/Projectiles/Boomerangs/Concept Boomerang.png");

				// Place it at the player's hand and then seperate it into the world
				_hand.CallDeferred("add_child", boomerang);
				boomerang.CallDeferred("reparent", GetParent().GetParent());

				// Create a new boomerang controller and set it in the body
				BoomerangController controller = new BoomerangController(speedMult: 1, sizeMult: 1, direction: _aimer.Rotation);
				boomerang.SetController(controller: controller, entityScale: 35.0f);
			}


			// Turn the aimer to the mouse
			_aimer.LookAt(GetGlobalMousePosition());
			

			// Handle 2D movement
			Vector2 velocity = new();

			if (Input.IsActionPressed("Move Up"))
			{
				velocity.Y -= _speed;
				walking = true;
			}
			if (Input.IsActionPressed("Move Down"))
			{
				velocity.Y += _speed;
                walking = true;
            }
			if (Input.IsActionPressed("Move Left"))
			{
				velocity.X -= _speed;
				_legs.FlipH = true;
                walking = true;
            }
			if (Input.IsActionPressed("Move Right"))
			{
				velocity.X += _speed;
                _legs.FlipH = false;
                walking = true;
            }

			if (walking)
			{
				_legs.Animation = "Walk";
			}
			else
			{
				_legs.Animation = "Idle";
			}

			_body.MoveAndCollide(velocity);
		}

	}
}
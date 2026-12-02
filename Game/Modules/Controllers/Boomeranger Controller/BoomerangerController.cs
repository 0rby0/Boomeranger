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

        private Marker2D _aimer;
        public override void _Ready()
        {
            // Create the aiming component
            _aimer = new Marker2D();
            _body.CallDeferred("add_child", _aimer);

            Marker2D _aimingDirection = new Marker2D
            {
                Position = new Vector2(50, 0)
            };
            _aimer.CallDeferred("add_child", _aimingDirection);

            Sprite2D _sprite = new Sprite2D
            {
                Texture = GD.Load<Texture2D>("res://Assets/Concept Boomerang.png")
            };

            _sprite.Scale = new Vector2(25.0f / _sprite.Texture.GetWidth(), 25.0f / _sprite.Texture.GetHeight());

            _aimingDirection.CallDeferred("add_child", _sprite);
        }

        // Player Input Handling
        private float _speed = 1.0f;
        public override void _Process(double delta)
        {
            // Turn the aimer to the mouse
            _aimer.LookAt(GetGlobalMousePosition());
            
            // Handle 2D movement
            Vector2 velocity = new();

            if (Input.IsActionPressed("ui_up"))
            {
                velocity.Y -= _speed;
            }

            if (Input.IsActionPressed("ui_down"))
            {
                velocity.Y += _speed;
            }

            if (Input.IsActionPressed("ui_left"))
            {
                velocity.X -= _speed;
            }

            if (Input.IsActionPressed("ui_right"))
            {
                velocity.X += _speed;
            }

            _body.MoveAndCollide(velocity);
        }

    }
}
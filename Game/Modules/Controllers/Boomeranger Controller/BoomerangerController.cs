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


        // Player Input Handling
        private float _speed = 1.0f;
        public override void _Process(double delta)
        {
            // Handle Aiming
            Vector2 mousePos = _body.GetViewport().GetMousePosition();
            Vector3 rayOrigin = _body.GetNode<Camera3D>("Creature Camera").ProjectRayOrigin(mousePos);
            Vector3 rayDirection = _body.GetNode<Camera3D>("Creature Camera").ProjectRayNormal(mousePos);

            Plane plane = new Plane(Vector3.Up, _body.GlobalPosition.Y);
            Vector3? hit = plane.IntersectsRay(rayOrigin, rayDirection);

            if (hit is not null)
            {
                Vector3 confirmedHit = (Vector3)hit;
                _body.GetNode<Marker3D>("Aim Pivot").LookAt(confirmedHit, Vector3.Up);
            }

            // Handle 2D movement
            Vector3 velocity = new();

            if (Input.IsActionPressed("ui_up"))
            {
                velocity.Z -= _speed;
            }

            if (Input.IsActionPressed("ui_down"))
            {
                velocity.Z += _speed;
            }

            if (Input.IsActionPressed("ui_left"))
            {
                velocity.X -= _speed;
            }

            if (Input.IsActionPressed("ui_right"))
            {
                velocity.X += _speed;
            }

            if (!_body.IsOnFloor())
            {
                velocity.Y -= 0.1f;
            }

            _body.MoveAndCollide(velocity);
        }

    }
}
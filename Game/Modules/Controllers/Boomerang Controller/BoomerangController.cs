using Godot;
using System;

namespace Boomeranger
{
	public partial class BoomerangController : ControllerBase
	{
        private float _speedMult;
        private float _sizeMult;
        private float _rotation;
        private Vector3 _velocity = new();

        // Take a body to control, speed, size, and direction when creating a new bullet
        public BoomerangController(float speedMult = 1.0f, float sizeMult = 1.0f, float direction = 0.0f)
        {
            _speedMult = speedMult;
            _sizeMult = sizeMult;
            _rotation = direction;
        }

        // Bullet Movement Handler
        public override void _Ready()
        {
            // Make the bullet the correct scale
            _body.Scale = new Vector3(_sizeMult, 1, _sizeMult);

            // Turn the bullet sprite in the right direction
            _body.Rotation = new Vector3(0, _rotation, 0);

            // Get the velocity of the bullet for the direction it will move
            _velocity.X = (float)Math.Cos(_rotation);
            _velocity.Z = (float)Math.Sin(_rotation);

            // Normalise the vector to avoid diagonals moving too fast
            Vector3 velNorm = _velocity.Normalized();

            // Multiply the entire thing by the speed the bullet should be moving
            _velocity.X = velNorm.X * _speedMult;
            _velocity.Z = velNorm.Z * _speedMult;

            _body.MoveAndCollide(_velocity);
        }

    }
}

using Godot;
using System;

namespace Boomeranger
{
	public partial class BoomerangController : ControllerBase
	{
        private float _speedMult;
        private float _sizeMult;
        private float _rotation;
        private Vector2 _velocity = new();

        private AnimatedSprite2D _sprite;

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
            // Set collision layer and check layers
            Collision.SetCollisionLayer(_body, [Collision.Layer.Projectile]);
            Collision.SetCollisionMask(_body, [Collision.Layer.Creature, Collision.Layer.Obstacle]);

            // Make the bullet the correct scale
            _body.Scale = new Vector2(_sizeMult, _sizeMult);

            // Turn the bullet sprite in the right direction
            _body.Rotation = _rotation;

            // Get the velocity of the bullet for the direction it will move
            _velocity.X = (float)Math.Cos(_rotation);
            _velocity.Y = (float)Math.Sin(_rotation);

            // Normalise the vector to avoid diagonals moving too fast
            Vector2 velNorm = _velocity.Normalized();

            // Multiply the entire thing by the speed the bullet should be moving
            _velocity.X = velNorm.X * _speedMult;
            _velocity.Y = velNorm.Y * _speedMult;

            _sprite = _body.GetNode<AnimatedSprite2D>("Sprite");
        }
        
        public override void _Process(double delta)
        {
            _sprite.Rotation += 0.1f;

            KinematicCollision2D collision = _body.MoveAndCollide(_velocity);
            if (collision is not null)
            {
                _velocity = _velocity.Bounce(collision.GetNormal());
            }
        }

    }
}

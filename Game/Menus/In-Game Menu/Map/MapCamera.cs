using Godot;
using System;
using System.Collections.Generic;

namespace Boomeranger
{
	public partial class MapCamera : Camera2D
	{
		private float _cameraAccel = 0.01f;
		private float _cameraMaxVelocity = 0.05f;
		private Vector2 _cameraVelocity = new();

		private Map _mapNode;

		public override void _Ready()
		{
			_mapNode = GetNode<Map>("../");
		}

		public override void _Process(double delta)
		{
			bool moving = false;

			if (Input.IsActionPressed("Menu Up"))
			{
				moving = true;
				if (_cameraVelocity.Y <= _cameraMaxVelocity) _cameraVelocity.Y += _cameraAccel;
			}
			if (Input.IsActionPressed("Menu Down"))
			{
				moving = true;
                if (_cameraVelocity.Y >= _cameraMaxVelocity * -1) _cameraVelocity.Y -= _cameraAccel;
			}
			if (Input.IsActionPressed("Menu Right"))
			{
				moving = true;
                if (_cameraVelocity.X >= _cameraMaxVelocity * -1) _cameraVelocity.X -= _cameraAccel;
			}
			if (Input.IsActionPressed("Menu Left"))
			{
				moving = true;
                if (_cameraVelocity.X <= _cameraMaxVelocity) _cameraVelocity.X += _cameraAccel;
			}

			if (moving) Position += _cameraVelocity;
			else _cameraVelocity = new Vector2(0, 0);
           
            _mapNode.CameraPosition = new Vector2((float)Math.Round(Position.X), (float)Math.Round(Position.Y));
		}

	}
}
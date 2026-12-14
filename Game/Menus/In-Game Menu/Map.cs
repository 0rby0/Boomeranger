using Godot;

namespace Boomeranger
{
	public partial class Map : Node2D
	{
		private Label _zoomLevelText;
		private Label _positionText;

		private int _zoomLevel;

		private Vector2 _playerPosition;
		private Vector2 _cameraPosition;
		private Vector2 _mousePosition;

        public override void _Ready()
        {
			_zoomLevelText = GetNode<Label>("Position Information/Zoom/Zoom Text");
			_positionText = GetNode<Label>("Position Information/Position");

			_playerPosition = GetNode<CharacterBody2D>("/root/Game Manager/Primary Player").Position;
        }
	}
}

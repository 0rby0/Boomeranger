using Godot;

namespace Boomeranger
{
	public partial class ControllerBase : Node2D
    {
        // The body which this controller instance is handling
        internal CharacterBody2D _body;
        public CharacterBody2D Body { set => _body = value; }
    }
}

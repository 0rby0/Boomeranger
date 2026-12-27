using Godot;

namespace Boomeranger
{
	public partial class ControllerBase : Node2D
    {
        // The body which this controller instance is handling
        internal CharacterBody2D _body;
        public CharacterBody2D Body { set => _body = value; }

        public override void _Process(double delta)
        {
            // Only do anything if the game is in the running state
            if (GameManager.Connection.CurrentState != GameManager.State.Play) return;

            Control(delta);
        }

        internal virtual void Control(double delta)
        {
            return;
        }

    }
}

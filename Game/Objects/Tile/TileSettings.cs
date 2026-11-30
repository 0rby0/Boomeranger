using Godot;

namespace Boomeranger
{
	public partial class TileSettings : MeshInstance3D
	{
		// Set the hitbox size when created
		public override void _Ready()
		{
            // Get the hitbox shape node
            CollisionShape3D node = GetNode<CollisionShape3D>("Hitbox/Shape");

			// Create a new shape and attach it to the hitbox
            BoxShape3D hitboxShape = new BoxShape3D();
			node.Shape = hitboxShape;

			// Set it to the correct size and position
            hitboxShape.Size = GetAabb().Size;
			node.Position = new Vector3 (0, GetAabb().Size.Y/2, 0);
        }

	}
}
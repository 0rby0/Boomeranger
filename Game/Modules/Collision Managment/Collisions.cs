using Godot;
using System.Collections.Generic;

namespace Boomeranger
{
    /// <summary>
    /// A helper class to simplify assigning and adjusting collision layers/masks.
    /// </summary>
    public static class Collision
    {
        /// <summary>
        /// An enum to attach each layer number to a human-readable name in code.
        /// <list type="table">
        /// <item>1 = Player</item>
        /// <item>2 = Creature</item>
        /// <item>4 = Projectile</item>
        /// <item>8 = Obstacle</item>
        /// </list>
        /// </summary>
	    public enum Layer
	    {
		    Player = 1,
		    Creature = 2,
		    Projectile = 4,
		    Obstacle = 8
	    }


        /// <summary>
        /// Overrides the collision layers of <paramref name="toSet"/> to the sum of <paramref name="layers"/>.
        /// </summary>
        /// <param name="toSet">The <typeparamref name="CollisionObject2D"/> to set the collision layers of.</param>
        /// <param name="layers">A <typeparamref name="List"/> of names from the <typeparamref name="Layer"/> enum.</param>
        public static void SetCollisionLayer(CollisionObject2D toSet, List<Layer> layers)
	    {
            uint layerInt = 0;

		    foreach (Layer layer in layers)
		    {
			    layerInt += (uint)layer;
		    }

		    toSet.CollisionLayer = layerInt;
	    }


        /// <summary>
        /// Adds the numeric values of the <typeparamref name="Layer"/>'s from the <typeparamref name="List"/>, <paramref name="layers"/> to the current <typeparamref name="CollisionLayer"/> of <paramref name="toSet"/>.
        /// </summary>
        /// <param name="toSet">The <typeparamref name="CollisionObject2D"/> to change the <typeparamref name="CollisionLayer"/> of.</param>
        /// <param name="layers">A <typeparamref name="List"/> of names from the <typeparamref name="Layer"/> enum.</param>
        public static void AddCollisionLayers(CollisionObject2D toSet, List<Layer> layers)
        {
            uint currentLayers = toSet.CollisionLayer;

            foreach (Layer layer in layers)
            {
                currentLayers += (uint)layer;
            }

            toSet.CollisionLayer = currentLayers;
        }


        /// <summary>
        /// Removes the numeric values of the <typeparamref name="Layer"/>'s from the <typeparamref name="List"/>, <paramref name="layers"/> from the current <typeparamref name="CollisionLayer"/> of <paramref name="toSet"/>.
        /// </summary>
        /// <param name="toSet">The <typeparamref name="CollisionObject2D"/> to change the <typeparamref name="CollisionLayer"/> of.</param>
        /// <param name="layers">A <typeparamref name="List"/> of names from the <typeparamref name="Layer"/> enum.</param>
        public static void RemoveCollisionLayers(CollisionObject2D toSet, List<Layer> layers)
        {
            uint currentLayers = toSet.CollisionLayer;

            foreach (Layer layer in layers)
            {
                currentLayers -= (uint)layer;
            }

            toSet.CollisionLayer = currentLayers;
        }


        /// <summary>
        /// Overrides the collision masks of <paramref name="toSet"/> to the sum of <paramref name="layers"/>.
        /// </summary>
        /// <param name="toSet">The <typeparamref name="CollisionObject2D"/> to set the collision masks of.</param>
        /// <param name="layers">A <typeparamref name="List"/> of names from the <typeparamref name="Layer"/> enum.</param>
        public static void SetCollisionMask(CollisionObject2D toSet, List<Layer> layers)
        {
            uint layerInt = 0;

            foreach (Layer layer in layers)
            {
                layerInt += (uint)layer;
            }

            toSet.CollisionMask = layerInt;
        }


        /// <summary>
        /// Adds the numeric values of the <typeparamref name="Layer"/>'s from the <typeparamref name="List"/>, <paramref name="layers"/> to the current <typeparamref name="CollisionMask"/> of <paramref name="toSet"/>.
        /// </summary>
        /// <param name="toSet">The <typeparamref name="CollisionObject2D"/> to change the <typeparamref name="CollisionMask"/> of.</param>
        /// <param name="layers">A <typeparamref name="List"/> of names from the <typeparamref name="Layer"/> enum.</param>
        public static void AddCollisionMasks(CollisionObject2D toSet, List<Layer> layers)
        {
            uint currentMasks = toSet.CollisionMask;

            foreach (Layer layer in layers)
            {
                currentMasks += (uint)layer;
            }

            toSet.CollisionMask = currentMasks;
        }


        /// <summary>
        /// Removes the numeric values of the <typeparamref name="Layer"/>'s from the <typeparamref name="List"/>, <paramref name="layers"/> from the current <typeparamref name="CollisionMask"/> of <paramref name="toSet"/>.
        /// </summary>
        /// <param name="toSet">The <typeparamref name="CollisionObject2D"/> to change the <typeparamref name="CollisionMask"/> of.</param>
        /// <param name="layers">A <typeparamref name="List"/> of names from the <typeparamref name="Layer"/> enum.</param>
        public static void RemoveCollisionMasks(CollisionObject2D toSet, List<Layer> layers)
        {
            uint currentMasks = toSet.CollisionMask;

            foreach (Layer layer in layers)
            {
                currentMasks -= (uint)layer;
            }

            toSet.CollisionMask = currentMasks;
        }

    }
}

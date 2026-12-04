using Godot;
using System.Collections.Generic;

public partial class Collision : Node
{
    // Layer Access Simplification
	public enum Layer
	{
		Player = 1,
		Creature = 2,
		Projectile = 4,
		Obstacle = 8
	}


    // Layer Management Methods
	public static void SetCollisionLayer(CollisionObject2D toSet, List<Layer> layers)
	{
		uint layerInt = 0;

		foreach (Layer layer in layers)
		{
			layerInt += (uint)layer;
		}

		toSet.CollisionLayer = layerInt;
	}

    public static void AddCollisionLayers(CollisionObject2D toSet, List<Layer> layers)
    {
        uint currentLayers = toSet.CollisionLayer;

        foreach (Layer layer in layers)
        {
            currentLayers += (uint)layer;
        }

        toSet.CollisionLayer = currentLayers;
    }

    public static void RemoveCollisionLayers(CollisionObject2D toSet, List<Layer> layers)
    {
        uint currentLayers = toSet.CollisionLayer;

        foreach (Layer layer in layers)
        {
            currentLayers -= (uint)layer;
        }

        toSet.CollisionLayer = currentLayers;
    }


    // Mask Management Methods
    public static void SetCollisionMask(CollisionObject2D toSet, List<Layer> layers)
    {
        uint layerInt = 0;

        foreach (Layer layer in layers)
        {
            layerInt += (uint)layer;
        }

        toSet.CollisionMask = layerInt;
    }

    public static void AddCollisionMasks(CollisionObject2D toSet, List<Layer> layers)
    {
        uint currentMasks = toSet.CollisionMask;

        foreach (Layer layer in layers)
        {
            currentMasks += (uint)layer;
        }

        toSet.CollisionMask = currentMasks;
    }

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

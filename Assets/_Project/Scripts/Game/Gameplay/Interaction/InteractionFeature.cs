using Game.Gameplay.Common.Systems;
using Game.Gameplay.Interaction.Systems;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Interaction
{
	public static class InteractionFeature
	{
		public static SystemsGroup Create(World world, Camera camera)
		{
			var group = world.CreateSystemsGroup();

			group.AddSystem(new InteractionRevealSystem());
			group.AddSystem(new InteractionFocusSystem());
			group.AddSystem(new InteractSystem());
			group.AddSystem(new ComponentCleanupSystem<InteractRequest>());
			group.AddSystem(new InteractionMarkerSystem(camera));
			group.AddSystem(new LateComponentCleanupSystem<Interacted>());

			return group;
		}
	}
}

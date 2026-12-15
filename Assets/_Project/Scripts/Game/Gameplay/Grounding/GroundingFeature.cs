using Game.Gameplay.Grounding.Systems;
using Scellecs.Morpeh;

namespace Game.Gameplay.Grounding
{
	public static class GroundingFeature
	{
		public static SystemsGroup Create(World world)
		{
			var group = world.CreateSystemsGroup();

			group.AddSystem(new GroundProbeSystem());
			group.AddSystem(new GroundedVelocitySystem());

			return group;
		}
	}
}

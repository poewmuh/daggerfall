using Game.Application.Audio;
using Game.Gameplay.Footsteps.Systems;
using Scellecs.Morpeh;

namespace Game.Gameplay.Footsteps
{
	public static class FootstepsFeature
	{
		public static SystemsGroup Create(World world, IAudioSystem audioSystem)
		{
			var group = world.CreateSystemsGroup();

			group.AddSystem(new FootstepSystem(audioSystem));

			return group;
		}
	}
}

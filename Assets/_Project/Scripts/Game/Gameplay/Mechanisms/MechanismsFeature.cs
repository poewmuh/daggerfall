using Game.Application.Audio;
using Game.Gameplay.Common.Systems;
using Game.Gameplay.Mechanisms.Systems;
using Game.Gameplay.Subtitles;
using MessagePipe;
using Scellecs.Morpeh;

namespace Game.Gameplay.Mechanisms
{
	public static class MechanismsFeature
	{
		public static SystemsGroup Create(World world, IAudioSystem audioSystem, IPublisher<SubtitleMessage> subtitlePublisher)
		{
			var group = world.CreateSystemsGroup();

			group.AddSystem(new LeverSystem());
			group.AddSystem(new SecretButtonSystem());
			group.AddSystem(new ActivationSoundSystem(audioSystem));
			group.AddSystem(new ActivationConditionsSystem());

			group.AddSystem(new DoorLockSystem());
			group.AddSystem(new DoorLockedNotifySystem(subtitlePublisher));
			group.AddSystem(new DoorInteractSystem());
			group.AddSystem(new DoorSoundSystem(audioSystem));
			group.AddSystem(new DoorOpenSystem());
			group.AddSystem(new DoorCloseSystem());
			group.AddSystem(new ComponentCleanupSystem<DoorOpenRequest>());
			group.AddSystem(new ComponentCleanupSystem<DoorCloseRequest>());

			group.AddSystem(new SecretWallSoundSystem(audioSystem));
			group.AddSystem(new SecretWallSystem());
			group.AddSystem(new MovingPlatformSystem());
			group.AddSystem(new PoseMotionSystem());

			return group;
		}
	}
}

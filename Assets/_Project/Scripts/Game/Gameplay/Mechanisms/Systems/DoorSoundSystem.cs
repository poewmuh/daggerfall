using System;
using Game.Application.Audio;
using Game.Gameplay.Interaction;
using Scellecs.Morpeh;

namespace Game.Gameplay.Mechanisms.Systems
{
	public sealed class DoorSoundSystem : ISystem
	{
		private readonly IAudioSystem _audioSystem;

		private Filter _opening;
		private Filter _closing;
		private Filter _refusing;

		private Stash<Door> _doorStash;
		private Stash<DoorSounds> _soundsStash;

		public World World { get; set; }

		public DoorSoundSystem(IAudioSystem audioSystem)
		{
			_audioSystem = audioSystem;
		}

		void IInitializer.OnAwake()
		{
			_opening = World.Filter
				.With<Door>()
				.With<DoorSounds>()
				.With<DoorOpenRequest>()
				.Without<DoorOpen>()
				.Build();

			_closing = World.Filter
				.With<Door>()
				.With<DoorSounds>()
				.With<DoorCloseRequest>()
				.With<DoorOpen>()
				.Build();

			_refusing = World.Filter
				.With<Door>()
				.With<DoorSounds>()
				.With<DoorLocked>()
				.With<Interacted>()
				.Build();

			_doorStash = World.GetStash<Door>();
			_soundsStash = World.GetStash<DoorSounds>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _opening)
			{
				_audioSystem.PlayOneShot(_soundsStash.Get(entity).Open, _doorStash.Get(entity).Leaf.position);
			}

			foreach (var entity in _closing)
			{
				_audioSystem.PlayOneShot(_soundsStash.Get(entity).Close, _doorStash.Get(entity).Leaf.position);
			}

			foreach (var entity in _refusing)
			{
				_audioSystem.PlayOneShot(_soundsStash.Get(entity).Locked, _doorStash.Get(entity).Leaf.position);
			}
		}

		void IDisposable.Dispose() { }
	}
}

using System;
using Game.Application.Audio;
using Game.Gameplay.Interaction;
using Scellecs.Morpeh;

namespace Game.Gameplay.Mechanisms.Systems
{
	public sealed class ActivationSoundSystem : ISystem
	{
		private readonly IAudioSystem _audioSystem;

		private Filter _filter;

		private Stash<ActivationSounds> _soundsStash;
		private Stash<Activated> _activatedStash;

		public World World { get; set; }

		public ActivationSoundSystem(IAudioSystem audioSystem)
		{
			_audioSystem = audioSystem;
		}

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<ActivationSounds>()
				.With<Interacted>()
				.Build();

			_soundsStash = World.GetStash<ActivationSounds>();
			_activatedStash = World.GetStash<Activated>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				ref var sounds = ref _soundsStash.Get(entity);
				var sound = _activatedStash.Has(entity) ? sounds.Activated : sounds.Deactivated;

				if (sound)
					_audioSystem.PlayOneShot(sound, sounds.Source.position);
			}
		}

		void IDisposable.Dispose() { }
	}
}

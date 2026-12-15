using System;
using Game.Application.Audio;
using Scellecs.Morpeh;

namespace Game.Gameplay.Mechanisms.Systems
{
	public sealed class SecretWallSoundSystem : ISystem
	{
		private readonly IAudioSystem _audioSystem;

		private Filter _filter;

		private Stash<SecretWall> _wallStash;
		private Stash<SecretWallSound> _soundStash;

		public World World { get; set; }

		public SecretWallSoundSystem(IAudioSystem audioSystem)
		{
			_audioSystem = audioSystem;
		}

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<SecretWall>()
				.With<SecretWallSound>()
				.With<ConditionsMet>()
				.Without<SecretWallLowered>()
				.Build();

			_wallStash = World.GetStash<SecretWall>();
			_soundStash = World.GetStash<SecretWallSound>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				_audioSystem.PlayOneShot(_soundStash.Get(entity).Lowering, _wallStash.Get(entity).Wall.position);
			}
		}

		void IDisposable.Dispose() { }
	}
}

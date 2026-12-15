using System;
using Scellecs.Morpeh;

namespace Game.Gameplay.Mechanisms.Systems
{
	public sealed class SecretWallSystem : ISystem
	{
		private Filter _filter;

		private Stash<SecretWall> _wallStash;
		private Stash<SecretWallLowered> _loweredStash;
		private Stash<PoseMotion> _motionStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<SecretWall>()
				.With<ConditionsMet>()
				.Without<SecretWallLowered>()
				.Build();

			_wallStash = World.GetStash<SecretWall>();
			_loweredStash = World.GetStash<SecretWallLowered>();
			_motionStash = World.GetStash<PoseMotion>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				ref var wall = ref _wallStash.Get(entity);

				_loweredStash.Set(entity);
				_motionStash.Play(entity, wall.Wall, wall.LoweredPose, wall.Duration);
			}
		}

		void IDisposable.Dispose() { }
	}
}

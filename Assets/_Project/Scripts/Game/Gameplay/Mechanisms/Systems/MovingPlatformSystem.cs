using System;
using Scellecs.Morpeh;

namespace Game.Gameplay.Mechanisms.Systems
{
	public sealed class MovingPlatformSystem : ISystem
	{
		private Filter _filter;
		private Stash<MovingPlatform> _platformStash;
		private Stash<ConditionsMet> _conditionsMetStash;
		private Stash<PlatformRaised> _raisedStash;
		private Stash<PoseMotion> _motionStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<MovingPlatform>()
				.With<ActivationConditions>()
				.Build();

			_platformStash = World.GetStash<MovingPlatform>();
			_conditionsMetStash = World.GetStash<ConditionsMet>();
			_raisedStash = World.GetStash<PlatformRaised>();
			_motionStash = World.GetStash<PoseMotion>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				var raise = _conditionsMetStash.Has(entity);
				if (raise == _raisedStash.Has(entity))
					continue;

				if (raise)
					_raisedStash.Set(entity);
				else
					_raisedStash.Remove(entity);

				ref var platform = ref _platformStash.Get(entity);
				var pose = raise ? platform.RaisedPose : platform.LoweredPose;
				_motionStash.Play(entity, platform.Platform, pose, platform.Duration);
			}
		}

		void IDisposable.Dispose() { }
	}
}

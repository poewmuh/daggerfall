using System;
using Game.Gameplay.Movement;
using Scellecs.Morpeh;

namespace Game.Gameplay.Grounding.Systems
{
	public sealed class GroundedVelocitySystem : IFixedSystem
	{
		private Filter _filter;

		private Stash<Grounded> _groundedStash;
		private Stash<GroundProbe> _probeStash;
		private Stash<Velocity> _velocityStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<Grounded>()
				.With<GroundProbe>()
				.With<Velocity>()
				.Build();

			_groundedStash = World.GetStash<Grounded>();
			_probeStash = World.GetStash<GroundProbe>();
			_velocityStash = World.GetStash<Velocity>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				_velocityStash.Get(entity).Value.y = _groundedStash.Get(entity).Offset / _probeStash.Get(entity).SmoothTime;
			}
		}

		void IDisposable.Dispose() { }
	}
}

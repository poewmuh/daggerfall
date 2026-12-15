using System;
using Game.Gameplay.Grounding;
using Scellecs.Morpeh;

namespace Game.Gameplay.Movement.Systems
{
	public sealed class FallVelocitySystem : IFixedSystem
	{
		private Filter _filter;

		private Stash<RigidbodyComponent> _rigidbodyStash;
		private Stash<Velocity> _velocityStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<Velocity>()
				.With<RigidbodyComponent>()
				.Without<Grounded>()
				.Build();

			_rigidbodyStash = World.GetStash<RigidbodyComponent>();
			_velocityStash = World.GetStash<Velocity>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				_velocityStash.Get(entity).Value.y = _rigidbodyStash.Get(entity).Value.linearVelocity.y;
			}
		}

		void IDisposable.Dispose() { }
	}
}

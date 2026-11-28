using System;
using Game.Gameplay.Damage;
using Game.Gameplay.Input;
using MessagePipe;
using Scellecs.Morpeh;

namespace Game.Gameplay.Feedback.Systems
{
	public sealed class PlayerDamageNotifySystem : ISystem
	{
		private readonly IPublisher<PlayerDamagedMessage> _publisher;

		private Filter _filter;
		private Stash<Health> _healthStash;
		private Stash<DamageTaken> _damageTakenStash;

		public World World { get; set; }

		public PlayerDamageNotifySystem(IPublisher<PlayerDamagedMessage> publisher)
		{
			_publisher = publisher;
		}

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<PlayerControlled>()
				.With<Health>()
				.With<DamageTaken>()
				.Build();

			_healthStash = World.GetStash<Health>();
			_damageTakenStash = World.GetStash<DamageTaken>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				var amount = _damageTakenStash.Get(entity).Amount;
				var max = _healthStash.Get(entity).Max;

				_publisher.Publish(new PlayerDamagedMessage(amount, max > 0f ? amount / max : 0f));
			}
		}

		void IDisposable.Dispose() { }
	}
}

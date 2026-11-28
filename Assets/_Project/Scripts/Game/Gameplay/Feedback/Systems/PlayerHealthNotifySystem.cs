using System;
using Game.Gameplay.Damage;
using Game.Gameplay.Input;
using MessagePipe;
using Scellecs.Morpeh;

namespace Game.Gameplay.Feedback.Systems
{
	public sealed class PlayerHealthNotifySystem : ISystem
	{
		private readonly IPublisher<PlayerHealthMessage> _publisher;

		private Filter _filter;
		private Stash<Health> _healthStash;
		private Stash<PublishedHealth> _publishedStash;

		public World World { get; set; }

		public PlayerHealthNotifySystem(IPublisher<PlayerHealthMessage> publisher)
		{
			_publisher = publisher;
		}

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<PlayerControlled>()
				.With<Health>()
				.Build();

			_healthStash = World.GetStash<Health>();
			_publishedStash = World.GetStash<PublishedHealth>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				var health = _healthStash.Get(entity);

				if (_publishedStash.Has(entity))
				{
					ref var published = ref _publishedStash.Get(entity);

					if (published.Current.Equals(health.Current) && published.Max.Equals(health.Max))
						continue;
				}

				_publishedStash.Set(entity, new PublishedHealth { Current = health.Current, Max = health.Max });
				_publisher.Publish(new PlayerHealthMessage(health.Current, health.Max));
			}
		}

		void IDisposable.Dispose() { }
	}
}

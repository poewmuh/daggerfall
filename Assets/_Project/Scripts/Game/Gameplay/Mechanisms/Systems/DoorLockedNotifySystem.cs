using System;
using Game.Gameplay.Interaction;
using Game.Gameplay.Subtitles;
using MessagePipe;
using Scellecs.Morpeh;

namespace Game.Gameplay.Mechanisms.Systems
{
	public sealed class DoorLockedNotifySystem : ISystem
	{
		private readonly IPublisher<SubtitleMessage> _subtitlePublisher;

		private Filter _filter;
		private Stash<Door> _doorStash;

		public World World { get; set; }

		public DoorLockedNotifySystem(IPublisher<SubtitleMessage> subtitlePublisher)
		{
			_subtitlePublisher = subtitlePublisher;
		}

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<Door>()
				.With<DoorLocked>()
				.With<Interacted>()
				.Build();

			_doorStash = World.GetStash<Door>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var door in _filter)
			{
				_subtitlePublisher.Publish(new SubtitleMessage(_doorStash.Get(door).LockedText));
			}
		}

		void IDisposable.Dispose() { }
	}
}

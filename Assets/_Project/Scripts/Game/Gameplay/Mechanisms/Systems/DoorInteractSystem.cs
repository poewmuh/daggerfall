using System;
using Game.Gameplay.Interaction;
using Scellecs.Morpeh;

namespace Game.Gameplay.Mechanisms.Systems
{
	public sealed class DoorInteractSystem : ISystem
	{
		private Filter _filter;

		private Stash<DoorOpen> _openStash;
		private Stash<DoorOpenRequest> _openRequestStash;
		private Stash<DoorCloseRequest> _closeRequestStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<Door>()
				.With<Interacted>()
				.Without<DoorLocked>()
				.Build();

			_openStash = World.GetStash<DoorOpen>();
			_openRequestStash = World.GetStash<DoorOpenRequest>();
			_closeRequestStash = World.GetStash<DoorCloseRequest>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var door in _filter)
			{
				if (_openStash.Has(door))
					_closeRequestStash.Set(door);
				else
					_openRequestStash.Set(door);
			}
		}

		void IDisposable.Dispose() { }
	}
}

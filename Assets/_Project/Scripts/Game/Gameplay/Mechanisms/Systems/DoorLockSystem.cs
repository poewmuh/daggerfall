using System;
using Scellecs.Morpeh;

namespace Game.Gameplay.Mechanisms.Systems
{
	public sealed class DoorLockSystem : ISystem
	{
		private Filter _doorsToUnlock;
		private Filter _doorsToLock;

		private Stash<DoorLocked> _lockedStash;
		private Stash<DoorOpenRequest> _openRequestStash;
		private Stash<DoorCloseRequest> _closeRequestStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_doorsToUnlock = World.Filter
				.With<Door>()
				.With<DoorLocked>()
				.With<ConditionsMet>()
				.Build();

			_doorsToLock = World.Filter
				.With<Door>()
				.With<ActivationConditions>()
				.Without<ConditionsMet>()
				.Without<DoorLocked>()
				.Build();

			_lockedStash = World.GetStash<DoorLocked>();
			_openRequestStash = World.GetStash<DoorOpenRequest>();
			_closeRequestStash = World.GetStash<DoorCloseRequest>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var door in _doorsToUnlock)
			{
				_lockedStash.Remove(door);
				_openRequestStash.Set(door);
			}

			foreach (var door in _doorsToLock)
			{
				_lockedStash.Set(door);
				_closeRequestStash.Set(door);
			}
		}

		void IDisposable.Dispose() { }
	}
}

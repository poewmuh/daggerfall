using System;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Mechanisms.Systems
{
	public sealed class DoorCloseSystem : ISystem
	{
		private Filter _filter;

		private Stash<Door> _doorStash;
		private Stash<DoorOpen> _openStash;
		private Stash<PoseMotion> _motionStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<Door>()
				.With<DoorCloseRequest>()
				.Build();

			_doorStash = World.GetStash<Door>();
			_openStash = World.GetStash<DoorOpen>();
			_motionStash = World.GetStash<PoseMotion>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				ref var door = ref _doorStash.Get(entity);
				var closedPose = new Pose(door.Leaf.localPosition, door.ClosedRotation);

				_openStash.Remove(entity);
				_motionStash.Play(entity, door.Leaf, closedPose, door.Duration);
			}
		}

		void IDisposable.Dispose() { }
	}
}

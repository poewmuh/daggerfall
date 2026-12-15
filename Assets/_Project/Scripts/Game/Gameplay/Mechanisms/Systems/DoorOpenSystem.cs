using System;
using Game.Gameplay.Common;
using Game.Gameplay.Input;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Mechanisms.Systems
{
	public sealed class DoorOpenSystem : ISystem
	{
		private Filter _players;
		private Filter _doors;

		private Stash<Position> _positionStash;
		private Stash<Door> _doorStash;
		private Stash<DoorOpen> _openStash;
		private Stash<PoseMotion> _motionStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_players = World.Filter
				.With<PlayerControlled>()
				.With<Position>()
				.Build();

			_doors = World.Filter
				.With<Door>()
				.With<DoorOpenRequest>()
				.Build();

			_positionStash = World.GetStash<Position>();
			_doorStash = World.GetStash<Door>();
			_openStash = World.GetStash<DoorOpen>();
			_motionStash = World.GetStash<PoseMotion>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var player in _players)
			{
				var playerPosition = _positionStash.Get(player).Value;

				foreach (var entity in _doors)
				{
					ref var door = ref _doorStash.Get(entity);

					_openStash.Set(entity);
					_motionStash.Play(entity, door.Leaf, GetPoseAwayFrom(playerPosition, in door), door.Duration);
				}
			}
		}

		private static Pose GetPoseAwayFrom(Vector3 playerPosition, in Door door)
		{
			var parentRotation = door.Leaf.rotation * Quaternion.Inverse(door.Leaf.localRotation);
			var doorNormal = parentRotation * door.ClosedRotation * Vector3.right;
			var isPlayerInFront = Vector3.Dot(doorNormal, playerPosition - door.Leaf.position) > 0f;
			var angle = isPlayerInFront ? -door.OpenAngle : door.OpenAngle;

			return new Pose(door.Leaf.localPosition, door.ClosedRotation * Quaternion.Euler(0f, angle, 0f));
		}

		void IDisposable.Dispose() { }
	}
}

using System;
using Game.Gameplay.Common;
using Game.Gameplay.Input;
using MessagePipe;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Objectives.Systems
{
	public sealed class LevelExitSystem : ISystem
	{
		private readonly IPublisher<LevelCompletedMessage> _completedPublisher;

		private Filter _players;
		private Filter _exits;

		private Stash<Position> _positionStash;
		private Stash<LevelExit> _exitStash;
		private Stash<LevelExitReached> _reachedStash;

		public World World { get; set; }

		public LevelExitSystem(IPublisher<LevelCompletedMessage> completedPublisher)
		{
			_completedPublisher = completedPublisher;
		}

		void IInitializer.OnAwake()
		{
			_players = World.Filter
				.With<PlayerControlled>()
				.With<Position>()
				.Build();

			_exits = World.Filter
				.With<LevelExit>()
				.Without<LevelExitReached>()
				.Build();

			_positionStash = World.GetStash<Position>();
			_exitStash = World.GetStash<LevelExit>();
			_reachedStash = World.GetStash<LevelExitReached>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var player in _players)
			{
				var position = _positionStash.Get(player).Value;

				foreach (var entity in _exits)
				{
					if (!IsInside(position, in _exitStash.Get(entity)))
						continue;

					_reachedStash.Set(entity);
					_completedPublisher.Publish(new LevelCompletedMessage());
				}
			}
		}

		private static bool IsInside(Vector3 position, in LevelExit exit)
		{
			var local = exit.Zone.InverseTransformPoint(position);

			return Mathf.Abs(local.x) <= exit.HalfSize.x
				&& Mathf.Abs(local.y) <= exit.HalfSize.y
				&& Mathf.Abs(local.z) <= exit.HalfSize.z;
		}

		void IDisposable.Dispose() { }
	}
}

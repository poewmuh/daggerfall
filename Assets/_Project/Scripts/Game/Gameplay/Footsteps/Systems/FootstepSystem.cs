using System;
using Game.Application.Audio;
using Game.Gameplay.Common;
using Game.Gameplay.Grounding;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Footsteps.Systems
{
	public sealed class FootstepSystem : ISystem
	{
		private readonly IAudioSystem _audioSystem;

		private Filter _filter;

		private Stash<Footsteps> _footstepsStash;
		private Stash<Position> _positionStash;
		private Stash<Grounded> _groundedStash;

		public World World { get; set; }

		public FootstepSystem(IAudioSystem audioSystem)
		{
			_audioSystem = audioSystem;
		}

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<Footsteps>()
				.With<Position>()
				.Build();

			_footstepsStash = World.GetStash<Footsteps>();
			_positionStash = World.GetStash<Position>();
			_groundedStash = World.GetStash<Grounded>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				ref var footsteps = ref _footstepsStash.Get(entity);
				var position = _positionStash.Get(entity).Value;
				var offset = Vector3.ProjectOnPlane(position - footsteps.LastPosition, Vector3.up);

				footsteps.LastPosition = position;

				if (!_groundedStash.Has(entity))
					continue;

				footsteps.Travelled += offset.magnitude;

				if (footsteps.Travelled < footsteps.StepDistance)
					continue;

				footsteps.Travelled = 0f;
				_audioSystem.PlayOneShot(footsteps.Sound, position);
			}
		}

		void IDisposable.Dispose() { }
	}
}

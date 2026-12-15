using System;
using Game.Gameplay.Interaction;
using Scellecs.Morpeh;

namespace Game.Gameplay.Mechanisms.Systems
{
	public sealed class LeverSystem : ISystem
	{
		private Filter _filter;

		private Stash<Lever> _leverStash;
		private Stash<Activated> _activatedStash;
		private Stash<PoseMotion> _motionStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<Lever>()
				.With<Interacted>()
				.Build();

			_leverStash = World.GetStash<Lever>();
			_activatedStash = World.GetStash<Activated>();
			_motionStash = World.GetStash<PoseMotion>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				ref var lever = ref _leverStash.Get(entity);

				if (_activatedStash.Has(entity))
				{
					_activatedStash.Remove(entity);
					_motionStash.Play(entity, lever.Stick, lever.OffPose, lever.Duration);
				}
				else
				{
					_activatedStash.Set(entity);
					_motionStash.Play(entity, lever.Stick, lever.OnPose, lever.Duration);
				}
			}
		}

		void IDisposable.Dispose() { }
	}
}

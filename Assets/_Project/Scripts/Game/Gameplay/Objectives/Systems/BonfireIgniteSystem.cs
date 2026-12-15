using System;
using Game.Gameplay.Interaction;
using Game.Gameplay.Mechanisms;
using Scellecs.Morpeh;

namespace Game.Gameplay.Objectives.Systems
{
	public sealed class BonfireIgniteSystem : ISystem
	{
		private Filter _filter;

		private Stash<Bonfire> _bonfireStash;
		private Stash<Activated> _activatedStash;
		private Stash<InteractionDisabled> _disabledStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<Bonfire>()
				.With<Interacted>()
				.Without<Activated>()
				.Build();

			_bonfireStash = World.GetStash<Bonfire>();
			_activatedStash = World.GetStash<Activated>();
			_disabledStash = World.GetStash<InteractionDisabled>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				_activatedStash.Set(entity);
				_disabledStash.Set(entity);
				_bonfireStash.Get(entity).Fire.SetActive(true);
			}
		}

		void IDisposable.Dispose() { }
	}
}

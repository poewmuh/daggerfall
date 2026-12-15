using System;
using Game.Gameplay.Actions;
using Scellecs.Morpeh;

namespace Game.Gameplay.Interaction.Systems
{
	public sealed class InteractSystem : ISystem
	{
		private Filter _requesters;
		private Filter _focused;

		private Stash<ActionBlockers> _actionBlockersStash;
		private Stash<Interacted> _interactedStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_requesters = World.Filter
				.With<InteractRequest>()
				.With<ActionBlockers>()
				.Build();

			_focused = World.Filter
				.With<InteractionFocused>()
				.Build();

			_actionBlockersStash = World.GetStash<ActionBlockers>();
			_interactedStash = World.GetStash<Interacted>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var requester in _requesters)
			{
				if (_actionBlockersStash.Get(requester).Value != ActionBlockReason.None)
					continue;

				foreach (var target in _focused)
				{
					_interactedStash.Set(target);
				}
			}
		}

		void IDisposable.Dispose() { }
	}
}

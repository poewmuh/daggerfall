using System;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Interaction.Systems
{
	public sealed class InteractionMarkerSystem : ILateSystem
	{
		private readonly Camera _camera;

		private Filter _filter;

		private Stash<Interactable> _interactableStash;
		private Stash<InteractionRevealed> _revealedStash;
		private Stash<InteractionFocused> _focusedStash;

		public World World { get; set; }

		public InteractionMarkerSystem(Camera camera)
		{
			_camera = camera;
		}

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<Interactable>()
				.Build();

			_interactableStash = World.GetStash<Interactable>();
			_revealedStash = World.GetStash<InteractionRevealed>();
			_focusedStash = World.GetStash<InteractionFocused>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				var marker = _interactableStash.Get(entity).Marker;

				marker.Show(_revealedStash.Has(entity), _focusedStash.Has(entity));
				marker.Face(_camera.transform);
			}
		}

		void IDisposable.Dispose() { }
	}
}

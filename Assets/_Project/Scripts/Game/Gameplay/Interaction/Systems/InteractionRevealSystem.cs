using System;
using Game.Gameplay.Common;
using Game.Gameplay.Input;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Interaction.Systems
{
	public sealed class InteractionRevealSystem : ISystem
	{
		private Filter _viewers;
		private Filter _interactables;

		private Stash<AimRay> _aimStash;
		private Stash<Interactable> _interactableStash;
		private Stash<InteractionDisabled> _disabledStash;
		private Stash<InteractionRevealed> _revealedStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_viewers = World.Filter
				.With<PlayerControlled>()
				.With<AimRay>()
				.Build();

			_interactables = World.Filter
				.With<Interactable>()
				.Build();

			_aimStash = World.GetStash<AimRay>();
			_interactableStash = World.GetStash<Interactable>();
			_disabledStash = World.GetStash<InteractionDisabled>();
			_revealedStash = World.GetStash<InteractionRevealed>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var viewer in _viewers)
			{
				var eye = _aimStash.Get(viewer).Origin;

				foreach (var entity in _interactables)
				{
					if (IsRevealed(entity, eye))
						_revealedStash.EnsureComponent(entity);
					else
						_revealedStash.Remove(entity);
				}
			}
		}

		private bool IsRevealed(Entity entity, Vector3 eye)
		{
			if (_disabledStash.Has(entity))
				return false;

			ref var interactable = ref _interactableStash.Get(entity);
			var point = interactable.Marker.Position;

			return Vector3.Distance(eye, point) <= interactable.Config.RevealRadius
				&& HasLineOfSight(eye, point, interactable.Root);
		}

		private static bool HasLineOfSight(Vector3 eye, Vector3 point, Transform root)
		{
			return !Physics.Linecast(eye, point, out var hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
				|| hit.transform.IsChildOf(root);
		}

		void IDisposable.Dispose() { }
	}
}

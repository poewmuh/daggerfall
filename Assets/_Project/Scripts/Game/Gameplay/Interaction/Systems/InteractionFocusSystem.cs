using System;
using Game.Gameplay.Common;
using Game.Gameplay.Input;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Interaction.Systems
{
	public sealed class InteractionFocusSystem : ISystem
	{
		private Filter _viewers;
		private Filter _revealed;
		private Filter _focused;

		private Stash<AimRay> _aimStash;
		private Stash<Interactable> _interactableStash;
		private Stash<InteractionFocused> _focusedStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_viewers = World.Filter
				.With<PlayerControlled>()
				.With<AimRay>()
				.Build();

			_revealed = World.Filter
				.With<Interactable>()
				.With<InteractionRevealed>()
				.Build();

			_focused = World.Filter
				.With<InteractionFocused>()
				.Build();

			_aimStash = World.GetStash<AimRay>();
			_interactableStash = World.GetStash<Interactable>();
			_focusedStash = World.GetStash<InteractionFocused>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _focused)
			{
				_focusedStash.Remove(entity);
			}

			foreach (var viewer in _viewers)
			{
				if (TryFindFocus(_aimStash.Get(viewer), out var focus))
					_focusedStash.Set(focus);
			}
		}

		private bool TryFindFocus(AimRay aim, out Entity focus)
		{
			focus = default;
			var found = false;
			var bestAngle = float.MaxValue;

			foreach (var entity in _revealed)
			{
				ref var interactable = ref _interactableStash.Get(entity);
				var toMarker = interactable.Marker.Position - aim.Origin;

				if (toMarker.magnitude > interactable.Config.UseRadius)
					continue;

				var angle = Vector3.Angle(aim.Direction, toMarker);

				if (angle > interactable.Config.FocusAngle || angle >= bestAngle)
					continue;

				bestAngle = angle;
				focus = entity;
				found = true;
			}

			return found;
		}

		void IDisposable.Dispose() { }
	}
}

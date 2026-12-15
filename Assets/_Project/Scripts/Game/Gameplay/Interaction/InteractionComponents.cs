using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Interaction
{
	public struct Interactable : IComponent
	{
		public Transform Root;
		public InteractionMarker Marker;
		public InteractionConfig Config;
	}

	public struct InteractionRevealed : IComponent { }

	public struct InteractionFocused : IComponent { }

	public struct InteractionDisabled : IComponent { }

	public struct InteractRequest : IComponent { }

	public struct Interacted : IComponent { }
}

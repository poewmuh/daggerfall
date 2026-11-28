using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Feedback
{
	public struct PublishedHealth : IComponent
	{
		public float Current;
		public float Max;
	}

	public struct HitFlashView : IComponent
	{
		public SpriteRenderer Renderer;
		public Color BaseColor;
		public Color FlashColor;
		public float Duration;
		public float TimeRemaining;
	}
}

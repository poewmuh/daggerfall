using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Feedback
{
	public struct AgentAnimationParameters : IComponent
	{
		public RuntimeAnimatorController Controller;
		public float BlendDuration;
		public float TurnDegreesPerSecond;
		public int Idle;
		public int Walk;
		public int Attack;
		public int Death;
		public int AttackProgress;
	}

	public struct AgentAnimationView : IComponent
	{
		public Animator Animator;
	}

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

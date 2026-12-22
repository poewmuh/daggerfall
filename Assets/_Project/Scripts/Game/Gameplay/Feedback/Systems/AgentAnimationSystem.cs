using System;
using Game.Gameplay.Combat;
using Game.Gameplay.Movement;
using Game.Gameplay.Navigation;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Feedback.Systems
{
	public sealed class AgentAnimationSystem : ISystem
	{
		private Filter _filter;
		private Stash<AgentAnimationView> _viewStash;
		private Stash<AgentAnimationParameters> _parametersStash;
		private Stash<Velocity> _velocityStash;
		private Stash<EquippedWeapon> _equippedStash;
		private Stash<AttackSwing> _swingStash;
		private Stash<AttackTiming> _timingStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<AgentAnimationView>()
				.With<AgentAnimationParameters>()
				.With<Velocity>()
				.Build();

			_viewStash = World.GetStash<AgentAnimationView>();
			_parametersStash = World.GetStash<AgentAnimationParameters>();
			_velocityStash = World.GetStash<Velocity>();
			_equippedStash = World.GetStash<EquippedWeapon>();
			_swingStash = World.GetStash<AttackSwing>();
			_timingStash = World.GetStash<AttackTiming>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				var animator = _viewStash.Get(entity).Animator;
				ref var animation = ref _parametersStash.Get(entity);
				var state = GetAnimation(entity, animator, animation);
				var current = animator.IsInTransition(0)
					? animator.GetNextAnimatorStateInfo(0)
					: animator.GetCurrentAnimatorStateInfo(0);

				if (current.fullPathHash != state)
					animator.CrossFadeInFixedTime(state, animation.BlendDuration, 0);
			}
		}

		private int GetAnimation(Entity entity, Animator animator, in AgentAnimationParameters animation)
		{
			if (_equippedStash.Has(entity))
			{
				var weapon = _equippedStash.Get(entity).Value;
				if (!World.IsDisposed(weapon) && _swingStash.Has(weapon))
				{
					ref var swing = ref _swingStash.Get(weapon);
					animator.SetFloat(animation.AttackProgress, swing.GetProgress(_timingStash.Get(weapon)));
					return animation.Attack;
				}
			}

			var velocity = PlanarMath.Flatten(_velocityStash.Get(entity).Value);
			return velocity.sqrMagnitude > 0.0001f ? animation.Walk : animation.Idle;
		}

		void IDisposable.Dispose() { }
	}
}

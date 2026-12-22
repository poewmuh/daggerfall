using System;
using Game.Gameplay.Damage;
using Game.Gameplay.Destroy;
using Scellecs.Morpeh;

namespace Game.Gameplay.Feedback.Systems
{
	public sealed class DeathPresentationSystem : ISystem
	{
		private Filter _filter;
		private Stash<AgentAnimationView> _viewStash;
		private Stash<AgentAnimationParameters> _parametersStash;
		private Stash<DestroySelfRequest> _destroyStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<Died>()
				.With<AgentAnimationView>()
				.With<AgentAnimationParameters>()
				.Build();

			_viewStash = World.GetStash<AgentAnimationView>();
			_parametersStash = World.GetStash<AgentAnimationParameters>();
			_destroyStash = World.GetStash<DestroySelfRequest>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				var animator = _viewStash.Get(entity).Animator;
				ref var animation = ref _parametersStash.Get(entity);

				if (_destroyStash.Has(entity))
					animator.transform.SetParent(null, true);

				animator.CrossFadeInFixedTime(animation.Death, animation.BlendDuration, 0);
				_viewStash.Remove(entity);
			}
		}

		void IDisposable.Dispose() { }
	}
}

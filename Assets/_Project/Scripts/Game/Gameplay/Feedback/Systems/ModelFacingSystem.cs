using System;
using Game.Gameplay.Movement;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Feedback.Systems
{
	public sealed class ModelFacingSystem : ISystem
	{
		private Filter _filter;
		private Stash<AgentAnimationView> _viewStash;
		private Stash<AgentAnimationParameters> _parametersStash;
		private Stash<FacingDirection> _facingStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<AgentAnimationView>()
				.With<AgentAnimationParameters>()
				.With<FacingDirection>()
				.Build();

			_viewStash = World.GetStash<AgentAnimationView>();
			_parametersStash = World.GetStash<AgentAnimationParameters>();
			_facingStash = World.GetStash<FacingDirection>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				var facing = _facingStash.Get(entity).Value;
				if (facing.sqrMagnitude < 0.0001f)
					continue;

				var model = _viewStash.Get(entity).Animator.transform;
				var target = Quaternion.LookRotation(facing);
				var speed = _parametersStash.Get(entity).TurnDegreesPerSecond;
				model.rotation = speed > 0f
					? Quaternion.RotateTowards(model.rotation, target, speed * deltaTime)
					: target;
			}
		}

		void IDisposable.Dispose() { }
	}
}

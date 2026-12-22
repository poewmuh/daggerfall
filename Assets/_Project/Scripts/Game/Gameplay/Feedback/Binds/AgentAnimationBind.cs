using Game.Gameplay.View;
using Scellecs.Morpeh;
using TriInspector;
using UnityEngine;

namespace Game.Gameplay.Feedback.Binds
{
	[RequireComponent(typeof(EntityInitializer))]
	public sealed class AgentAnimationBind : MonoBehaviour, IEntityBind
	{
		[Required]
		[SerializeField] private Animator _animator;

		void IEntityBind.Bind(Entity entity, World world)
		{
			if (!_animator || _animator.transform.parent != transform)
			{
				Debug.LogError("Agent animator must be on a direct child of the agent.", this);
				return;
			}

			var parameters = world.GetStash<AgentAnimationParameters>();
			if (!parameters.Has(entity) || !parameters.Get(entity).Controller)
			{
				Debug.LogError("AgentAnimationBind requires an AgentAnimationTrait with a configured controller.", this);
				return;
			}

			ref var animation = ref parameters.Get(entity);
			_animator.runtimeAnimatorController = animation.Controller;
			if (!MatchesController(animation))
			{
				Debug.LogError($"Check animation state paths and the attack progress float in {animation.Controller.name}.", this);
				return;
			}

			world.GetStash<AgentAnimationView>().Set(entity, new AgentAnimationView { Animator = _animator });
		}

		void IEntityBind.Unbind(Entity entity, World world)
		{
			world.GetStash<AgentAnimationView>().Remove(entity);
		}

		private bool MatchesController(in AgentAnimationParameters animation)
		{
			if (!_animator.HasState(0, animation.Idle) || !_animator.HasState(0, animation.Walk)
				|| !_animator.HasState(0, animation.Attack) || !_animator.HasState(0, animation.Death))
				return false;

			foreach (var parameter in _animator.parameters)
			{
				if (parameter.nameHash == animation.AttackProgress)
					return parameter.type == AnimatorControllerParameterType.Float;
			}

			return false;
		}
	}
}

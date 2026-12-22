using TriInspector;
using UnityEngine;

namespace Game.Gameplay.Feedback
{
	[CreateAssetMenu(fileName = "AgentAnimationConfig", menuName = "_Project/Gameplay/Agent Animation Config")]
	public sealed class AgentAnimationConfig : ScriptableObject
	{
		[Required]
		[SerializeField] private RuntimeAnimatorController _controller;
		[SerializeField, Min(0f)] private float _blendDuration = 0.1f;
		[SerializeField, Min(0f)] private float _turnDegreesPerSecond;
		[SerializeField, Required] private string _idleState = "Base Layer.Idle";
		[SerializeField, Required] private string _walkState = "Base Layer.Walk";
		[SerializeField, Required] private string _attackState = "Base Layer.Attack";
		[SerializeField, Required] private string _deathState = "Base Layer.Death";
		[SerializeField, Required] private string _attackProgressParameter = "AttackProgress";

		public AgentAnimationParameters CreateParameters()
		{
			return new AgentAnimationParameters
			{
				Controller = _controller,
				BlendDuration = _blendDuration,
				TurnDegreesPerSecond = _turnDegreesPerSecond,
				Idle = Animator.StringToHash(_idleState),
				Walk = Animator.StringToHash(_walkState),
				Attack = Animator.StringToHash(_attackState),
				Death = Animator.StringToHash(_deathState),
				AttackProgress = Animator.StringToHash(_attackProgressParameter)
			};
		}
	}
}

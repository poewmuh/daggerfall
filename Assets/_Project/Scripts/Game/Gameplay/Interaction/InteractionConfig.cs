using TriInspector;
using UnityEngine;

namespace Game.Gameplay.Interaction
{
	[CreateAssetMenu(fileName = "InteractionConfig", menuName = "_Project/Gameplay/Interaction Config")]
	public sealed class InteractionConfig : ScriptableObject
	{
		[SerializeField, Min(0f)] private float _revealRadius = 10f;
		[ValidateInput(nameof(ValidateUseRadius))]
		[SerializeField, Min(0f)] private float _useRadius = 2.5f;
		[SerializeField, Range(0f, 90f)] private float _focusAngle = 35f;

		public float RevealRadius => _revealRadius;
		public float UseRadius => _useRadius;
		public float FocusAngle => _focusAngle;

		private TriValidationResult ValidateUseRadius()
		{
			return _useRadius <= _revealRadius
				? TriValidationResult.Valid
				: TriValidationResult.Error("Use radius must not exceed reveal radius.");
		}
	}
}

using Game.Gameplay.Feedback;
using MessagePipe;
using R3;
using UnityEngine;
using VContainer;

namespace Game.Overlays.Hud
{
	public sealed class HealthBarView : MonoBehaviour
	{
		[SerializeField] private RectTransform _fill;

		[Inject] private ISubscriber<PlayerHealthMessage> _healthSubscriber;

		private void Awake()
		{
			_healthSubscriber.Subscribe(Apply).AddTo(this);
		}

		private void Apply(PlayerHealthMessage message)
		{
			var anchorMax = _fill.anchorMax;
			anchorMax.x = Mathf.Clamp01(message.Normalized);
			_fill.anchorMax = anchorMax;
		}
	}
}

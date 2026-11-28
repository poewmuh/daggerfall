using DG.Tweening;
using Game.Gameplay.Feedback;
using MessagePipe;
using R3;
using UnityEngine;
using VContainer;

namespace Game.Overlays.Hud
{
	public sealed class DamageVignetteView : MonoBehaviour
	{
		[SerializeField] private CanvasGroup _canvasGroup;
		[SerializeField, Range(0f, 1f)] private float _minAlpha = 0.35f;
		[SerializeField, Range(0f, 1f)] private float _maxAlpha = 0.85f;
		[SerializeField, Range(0.01f, 1f)] private float _fullIntensityDamage = 0.25f;
		[SerializeField, Min(0.01f)] private float _fadeDuration = 0.45f;

		[Inject] private ISubscriber<PlayerDamagedMessage> _damagedSubscriber;

		private Tween _fade;

		private void Awake()
		{
			_canvasGroup.alpha = 0f;
			_damagedSubscriber.Subscribe(Flash).AddTo(this);
		}

		private void Flash(PlayerDamagedMessage message)
		{
			var intensity = Mathf.Clamp01(message.NormalizedAmount / _fullIntensityDamage);
			var peak = Mathf.Lerp(_minAlpha, _maxAlpha, intensity);

			_fade?.Kill();
			_canvasGroup.alpha = Mathf.Max(_canvasGroup.alpha, peak);
			_fade = DOTween
				.To(() => _canvasGroup.alpha, alpha => _canvasGroup.alpha = alpha, 0f, _fadeDuration)
				.SetEase(Ease.OutQuad)
				.SetLink(gameObject);
		}

		private void OnDestroy()
		{
			_fade?.Kill();
		}
	}
}

using DG.Tweening;
using Game.Gameplay.Subtitles;
using MessagePipe;
using R3;
using UnityEngine;
using UnityEngine.Localization.Components;
using VContainer;

namespace Game.Overlays.SubtitleOverlay
{
	public sealed class SubtitleOverlay : BaseOverlay
	{
		[SerializeField] private CanvasGroup _canvasGroup;
		[SerializeField] private LocalizeStringEvent _text;
		[SerializeField, Min(0f)] private float _fadeDuration = 0.25f;
		[SerializeField, Min(0f)] private float _showDuration = 2.5f;

		[Inject] private ISubscriber<SubtitleMessage> _subtitleSubscriber;

		private Sequence _sequence;

		private void Awake()
		{
			_canvasGroup.alpha = 0f;
			_subtitleSubscriber.Subscribe(Show).AddTo(this);
		}

		private void Show(SubtitleMessage message)
		{
			_text.StringReference = message.Text;

			_sequence?.Kill();
			_sequence = DOTween.Sequence()
				.Append(Fade(1f))
				.AppendInterval(_showDuration)
				.Append(Fade(0f))
				.SetLink(gameObject);
		}

		private Tween Fade(float alpha)
		{
			return DOTween.To(() => _canvasGroup.alpha, value => _canvasGroup.alpha = value, alpha, _fadeDuration);
		}
	}
}

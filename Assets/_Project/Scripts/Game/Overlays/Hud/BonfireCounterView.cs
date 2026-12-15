using DG.Tweening;
using Game.Gameplay.Objectives;
using MessagePipe;
using R3;
using UnityEngine;
using UnityEngine.Localization.Components;
using VContainer;

namespace Game.Overlays.Hud
{
	public sealed class BonfireCounterView : MonoBehaviour
	{
		[SerializeField] private CanvasGroup _canvasGroup;
		[SerializeField] private LocalizeStringEvent _text;
		[SerializeField, Min(0f)] private float _fadeDuration = 0.5f;

		[Inject] private ISubscriber<BonfireProgressMessage> _progressSubscriber;

		private void Awake()
		{
			_canvasGroup.alpha = 0f;
			_text.enabled = false;
			_progressSubscriber.Subscribe(Show).AddTo(this);
		}

		private void Show(BonfireProgressMessage message)
		{
			_text.StringReference.Arguments = new object[] { message.Lit, message.Total };
			_text.enabled = true;
			_text.RefreshString();

			DOTween
				.To(() => _canvasGroup.alpha, value => _canvasGroup.alpha = value, 1f, _fadeDuration)
				.SetLink(gameObject);
		}
	}
}

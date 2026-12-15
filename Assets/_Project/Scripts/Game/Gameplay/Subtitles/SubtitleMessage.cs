using UnityEngine.Localization;

namespace Game.Gameplay.Subtitles
{
	public readonly struct SubtitleMessage
	{
		public LocalizedString Text { get; }

		public SubtitleMessage(LocalizedString text)
		{
			Text = text;
		}
	}
}

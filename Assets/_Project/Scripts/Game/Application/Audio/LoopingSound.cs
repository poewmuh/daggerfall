using UnityEngine;

namespace Game.Application.Audio
{
	[RequireComponent(typeof(AudioSource))]
	public sealed class LoopingSound : MonoBehaviour
	{
		[SerializeField] private SoundConfig _sound;

		private AudioSource _source;

		private void Awake()
		{
			_source = GetComponent<AudioSource>();
		}

		private void OnEnable()
		{
			_sound.ApplyTo(_source);
			_source.loop = true;
			_source.spatialBlend = 1f;
			_source.Play();
		}
	}
}

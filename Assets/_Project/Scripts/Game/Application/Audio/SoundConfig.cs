using System;
using TriInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Application.Audio
{
	[CreateAssetMenu(fileName = "SoundConfig", menuName = "_Project/Audio/Sound Config")]
	public sealed class SoundConfig : ScriptableObject
	{
		[Required]
		[SerializeField] private AudioClip[] _clips = Array.Empty<AudioClip>();
		[SerializeField, Range(0f, 1f)] private float _volume = 1f;
		[SerializeField, Range(0f, 0.5f)] private float _pitchVariation = 0.05f;
		[SerializeField, Min(0.1f)] private float _minDistance = 1.5f;
		[SerializeField, Min(0.1f)] private float _maxDistance = 15f;

		public void ApplyTo(AudioSource source)
		{
			source.clip = _clips[Random.Range(0, _clips.Length)];
			source.volume = _volume;
			source.pitch = 1f + Random.Range(-_pitchVariation, _pitchVariation);
			source.rolloffMode = AudioRolloffMode.Linear;
			source.minDistance = _minDistance;
			source.maxDistance = _maxDistance;
		}
	}
}

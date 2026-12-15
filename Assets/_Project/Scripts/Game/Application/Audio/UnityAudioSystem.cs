using System.Collections.Generic;
using UnityEngine;

namespace Game.Application.Audio
{
	public class UnityAudioSystem : MonoBehaviour, IAudioSystem
	{
		private readonly List<AudioSource> _oneShots = new();
		private readonly Dictionary<SoundConfig, AudioSource> _ambients = new();

		private AudioSource _music;

		void IAudioSystem.PlayOneShot(SoundConfig sound)
		{
			Play(GetFreeOneShot(), sound, 0f);
		}

		void IAudioSystem.PlayOneShot(SoundConfig sound, Vector3 worldPosition)
		{
			var source = GetFreeOneShot();
			source.transform.position = worldPosition;

			Play(source, sound, 1f);
		}

		void IAudioSystem.PlayMusic(SoundConfig sound)
		{
			if (!_music)
				_music = CreateSource("Music", true);

			Play(_music, sound, 0f);
		}

		void IAudioSystem.StopMusic()
		{
			if (_music)
				_music.Stop();
		}

		void IAudioSystem.PlayAmbient(SoundConfig sound)
		{
			if (_ambients.ContainsKey(sound))
				return;

			var source = CreateSource(sound.name, true);
			_ambients.Add(sound, source);

			Play(source, sound, 0f);
		}

		void IAudioSystem.StopAmbient(SoundConfig sound)
		{
			if (_ambients.Remove(sound, out var source))
				DestroySource(source);
		}

		void IAudioSystem.StopAllAmbient()
		{
			foreach (var source in _ambients.Values)
			{
				DestroySource(source);
			}

			_ambients.Clear();
		}

		private AudioSource GetFreeOneShot()
		{
			foreach (var source in _oneShots)
			{
				if (!source.isPlaying)
					return source;
			}

			var created = CreateSource("OneShot", false);
			_oneShots.Add(created);

			return created;
		}

		private AudioSource CreateSource(string sourceName, bool loop)
		{
			var source = new GameObject(sourceName).AddComponent<AudioSource>();
			source.transform.SetParent(transform, false);
			source.playOnAwake = false;
			source.loop = loop;

			return source;
		}

		private static void Play(AudioSource source, SoundConfig sound, float spatialBlend)
		{
			sound.ApplyTo(source);
			source.spatialBlend = spatialBlend;
			source.Play();
		}

		private static void DestroySource(AudioSource source)
		{
			if (source)
				Destroy(source.gameObject);
		}
	}
}

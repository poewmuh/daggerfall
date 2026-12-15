using UnityEngine;

namespace Game.Application.Audio
{
	public interface IAudioSystem
	{
		void PlayOneShot(SoundConfig sound);
		void PlayOneShot(SoundConfig sound, Vector3 worldPosition);

		void PlayMusic(SoundConfig sound);
		void StopMusic();

		void PlayAmbient(SoundConfig sound);
		void StopAmbient(SoundConfig sound);
		void StopAllAmbient();
	}
}

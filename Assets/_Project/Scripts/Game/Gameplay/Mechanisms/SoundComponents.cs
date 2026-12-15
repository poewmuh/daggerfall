using Game.Application.Audio;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Mechanisms
{
	public struct ActivationSounds : IComponent
	{
		public Transform Source;
		public SoundConfig Activated;
		public SoundConfig Deactivated;
	}

	public struct DoorSounds : IComponent
	{
		public SoundConfig Open;
		public SoundConfig Close;
		public SoundConfig Locked;
	}

	public struct SecretWallSound : IComponent
	{
		public SoundConfig Lowering;
	}
}

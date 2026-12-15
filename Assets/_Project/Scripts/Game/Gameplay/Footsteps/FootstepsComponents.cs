using Game.Application.Audio;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Footsteps
{
	public struct Footsteps : IComponent
	{
		public SoundConfig Sound;
		public float StepDistance;
		public float Travelled;
		public Vector3 LastPosition;
	}
}

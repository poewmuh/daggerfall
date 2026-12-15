using System;
using Game.Application.Audio;
using Game.Gameplay.Agent;
using Scellecs.Morpeh;
using TriInspector;
using UnityEngine;

namespace Game.Gameplay.Footsteps
{
	[Serializable]
	public sealed class FootstepsTrait : IAgentTrait
	{
		[Required]
		[SerializeField] private SoundConfig _sound;
		[SerializeField, Min(0.1f)] private float _stepDistance = 2.2f;

		public void Install(Entity entity, World world)
		{
			world.GetStash<Footsteps>().Set(entity, new Footsteps
			{
				Sound = _sound,
				StepDistance = _stepDistance
			});
		}
	}
}

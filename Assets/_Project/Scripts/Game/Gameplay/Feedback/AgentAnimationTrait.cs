using System;
using Game.Gameplay.Agent;
using Scellecs.Morpeh;
using TriInspector;
using UnityEngine;

namespace Game.Gameplay.Feedback
{
	[Serializable]
	public sealed class AgentAnimationTrait : IAgentTrait
	{
		[Required, InlineEditor]
		[SerializeField] private AgentAnimationConfig _config;

		public void Install(Entity entity, World world)
		{
			if (_config)
				world.GetStash<AgentAnimationParameters>().Set(entity, _config.CreateParameters());
		}
	}
}

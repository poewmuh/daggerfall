using System;
using Game.Gameplay.View;
using Scellecs.Morpeh;
using TriInspector;
using UnityEngine;

namespace Game.Gameplay.Mechanisms
{
	[Serializable]
	public sealed class SourceActivatedCondition : IActivationCondition
	{
		[Required]
		[SerializeField] private EntityInitializer _source;

		bool IActivationCondition.IsMet(World world)
		{
			return world.GetStash<Activated>().Has(_source.Entity);
		}
	}
}

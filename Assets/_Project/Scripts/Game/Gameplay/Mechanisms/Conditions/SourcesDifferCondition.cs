using System;
using Game.Gameplay.View;
using Scellecs.Morpeh;
using TriInspector;
using UnityEngine;

namespace Game.Gameplay.Mechanisms
{
	[Serializable]
	public sealed class SourcesDifferCondition : IActivationCondition
	{
		[Required]
		[SerializeField] private EntityInitializer _first;

		[Required]
		[SerializeField] private EntityInitializer _second;

		bool IActivationCondition.IsMet(World world)
		{
			var activated = world.GetStash<Activated>();
			return activated.Has(_first.Entity) != activated.Has(_second.Entity);
		}
	}
}

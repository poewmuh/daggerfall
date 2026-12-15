using System;
using Game.Gameplay.View;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Mechanisms.Binds
{
	public sealed class ActivationConditionsBind : MonoBehaviour, IEntityBind
	{
		[SerializeReference] private IActivationCondition[] _conditions = Array.Empty<IActivationCondition>();

		void IEntityBind.Bind(Entity entity, World world)
		{
			world.GetStash<ActivationConditions>().Set(entity, new ActivationConditions { Value = _conditions });
		}

		void IEntityBind.Unbind(Entity entity, World world)
		{
			world.GetStash<ActivationConditions>().Remove(entity);
		}
	}
}

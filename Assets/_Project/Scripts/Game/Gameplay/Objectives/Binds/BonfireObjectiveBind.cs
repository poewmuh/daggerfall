using Game.Gameplay.View;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Objectives.Binds
{
	public sealed class BonfireObjectiveBind : MonoBehaviour, IEntityBind
	{
		void IEntityBind.Bind(Entity entity, World world)
		{
			world.GetStash<BonfireObjective>().Set(entity);
		}

		void IEntityBind.Unbind(Entity entity, World world)
		{
			world.GetStash<BonfireObjective>().Remove(entity);
		}
	}
}

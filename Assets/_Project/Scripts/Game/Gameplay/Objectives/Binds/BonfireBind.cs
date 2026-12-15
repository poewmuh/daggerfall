using Game.Gameplay.View;
using Scellecs.Morpeh;
using TriInspector;
using UnityEngine;

namespace Game.Gameplay.Objectives.Binds
{
	public sealed class BonfireBind : MonoBehaviour, IEntityBind
	{
		[Required]
		[SerializeField] private GameObject _fire;

		void IEntityBind.Bind(Entity entity, World world)
		{
			world.GetStash<Bonfire>().Set(entity, new Bonfire { Fire = _fire });
		}

		void IEntityBind.Unbind(Entity entity, World world)
		{
			world.GetStash<Bonfire>().Remove(entity);
		}
	}
}

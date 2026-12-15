using Game.Gameplay.View;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Objectives.Binds
{
	public sealed class LevelExitBind : MonoBehaviour, IEntityBind
	{
		[SerializeField] private Vector3 _size = new(2f, 2f, 2f);

		void IEntityBind.Bind(Entity entity, World world)
		{
			world.GetStash<LevelExit>().Set(entity, new LevelExit { Zone = transform, HalfSize = _size * 0.5f });
		}

		void IEntityBind.Unbind(Entity entity, World world)
		{
			world.GetStash<LevelExit>().Remove(entity);
		}

		private void OnDrawGizmos()
		{
			Gizmos.matrix = transform.localToWorldMatrix;
			Gizmos.color = Color.green;
			Gizmos.DrawWireCube(Vector3.zero, _size);
		}
	}
}

using Game.Gameplay.View;
using UnityEngine;

namespace Game.Gameplay.Spawn
{
	[RequireComponent(typeof(EntityInitializer))]
	public sealed class SceneEntityAuthoring : MonoBehaviour
	{
		public EntityInitializer EntityInitializer => GetComponent<EntityInitializer>();
	}
}

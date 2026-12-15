using Game.Gameplay.View;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Mechanisms.Binds
{
	public sealed class SecretWallBind : MonoBehaviour, IEntityBind
	{
		[SerializeField] private float _loweredHeight = -2f;
		[SerializeField, Min(0.01f)] private float _duration = 2.5f;

		void IEntityBind.Bind(Entity entity, World world)
		{
			var loweredPose = transform.GetLocalPose();
			loweredPose.position.y = _loweredHeight;

			world.GetStash<SecretWall>().Set(entity, new SecretWall
			{
				Wall = transform,
				LoweredPose = loweredPose,
				Duration = _duration
			});
		}

		void IEntityBind.Unbind(Entity entity, World world)
		{
			world.GetStash<SecretWall>().Remove(entity);
		}
	}
}

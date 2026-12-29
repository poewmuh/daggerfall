using Game.Gameplay.View;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Mechanisms.Binds
{
	public sealed class MovingPlatformBind : MonoBehaviour, IEntityBind
	{
		[SerializeField, Min(0.01f)] private float _lift = 2f;
		[SerializeField, Min(0.01f)] private float _duration = 1.5f;

		void IEntityBind.Bind(Entity entity, World world)
		{
			var loweredPose = transform.GetLocalPose();
			var raisedPose = loweredPose;
			raisedPose.position.y += _lift;

			world.GetStash<MovingPlatform>().Set(entity, new MovingPlatform
			{
				Platform = transform,
				LoweredPose = loweredPose,
				RaisedPose = raisedPose,
				Duration = _duration
			});
		}

		void IEntityBind.Unbind(Entity entity, World world)
		{
			world.GetStash<MovingPlatform>().Remove(entity);
			world.GetStash<PlatformRaised>().Remove(entity);
		}
	}
}

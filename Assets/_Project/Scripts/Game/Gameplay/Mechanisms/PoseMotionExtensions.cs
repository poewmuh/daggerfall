using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Mechanisms
{
	public static class PoseMotionExtensions
	{
		public static Pose GetLocalPose(this Transform transform)
		{
			return new Pose(transform.localPosition, transform.localRotation);
		}

		public static void Play(this Stash<PoseMotion> stash, Entity entity, Transform target, Pose pose, float duration)
		{
			stash.Set(entity, new PoseMotion
			{
				Target = target,
				From = target.GetLocalPose(),
				To = pose,
				Duration = duration
			});
		}
	}
}

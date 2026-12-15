using System;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Mechanisms.Systems
{
	public sealed class PoseMotionSystem : ISystem
	{
		private Filter _filter;
		private Stash<PoseMotion> _motionStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<PoseMotion>()
				.Build();

			_motionStash = World.GetStash<PoseMotion>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				ref var motion = ref _motionStash.Get(entity);
				motion.Elapsed += deltaTime;

				var progress = Mathf.SmoothStep(0f, 1f, motion.Elapsed / motion.Duration);

				motion.Target.SetLocalPositionAndRotation(
					Vector3.Lerp(motion.From.position, motion.To.position, progress),
					Quaternion.Slerp(motion.From.rotation, motion.To.rotation, progress));

				if (motion.Elapsed >= motion.Duration)
					_motionStash.Remove(entity);
			}
		}

		void IDisposable.Dispose() { }
	}
}

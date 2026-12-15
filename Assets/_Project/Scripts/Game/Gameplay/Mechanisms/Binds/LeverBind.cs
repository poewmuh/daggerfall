using Game.Gameplay.View;
using Scellecs.Morpeh;
using TriInspector;
using UnityEngine;

namespace Game.Gameplay.Mechanisms.Binds
{
	public sealed class LeverBind : MonoBehaviour, IEntityBind
	{
		[Required]
		[SerializeField] private Transform _stick;
		[SerializeField] private Vector3 _onRotation = new(0f, 0f, 22.8f);
		[SerializeField, Min(0.01f)] private float _duration = 0.35f;

		void IEntityBind.Bind(Entity entity, World world)
		{
			world.GetStash<Lever>().Set(entity, new Lever
			{
				Stick = _stick,
				OffPose = _stick.GetLocalPose(),
				OnPose = new Pose(_stick.localPosition, Quaternion.Euler(_onRotation)),
				Duration = _duration
			});
		}

		void IEntityBind.Unbind(Entity entity, World world)
		{
			world.GetStash<Lever>().Remove(entity);
		}
	}
}

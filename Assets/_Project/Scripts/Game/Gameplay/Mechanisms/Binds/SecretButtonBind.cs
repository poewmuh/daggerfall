using Game.Gameplay.View;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Mechanisms.Binds
{
	public sealed class SecretButtonBind : MonoBehaviour, IEntityBind
	{
		[SerializeField] private Vector3 _pressOffset = new(0.05f, 0f, 0f);
		[SerializeField, Min(0.01f)] private float _duration = 0.4f;

		void IEntityBind.Bind(Entity entity, World world)
		{
			var pose = transform.GetLocalPose();

			world.GetStash<SecretButton>().Set(entity, new SecretButton
			{
				Button = transform,
				PressedPose = new Pose(pose.position + pose.rotation * _pressOffset, pose.rotation),
				Duration = _duration
			});
		}

		void IEntityBind.Unbind(Entity entity, World world)
		{
			world.GetStash<SecretButton>().Remove(entity);
		}
	}
}

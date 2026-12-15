using Game.Gameplay.View;
using Scellecs.Morpeh;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Gameplay.Mechanisms.Binds
{
	public sealed class DoorBind : MonoBehaviour, IEntityBind
	{
		[SerializeField, Range(0f, 170f)] private float _openAngle = 90f;
		[SerializeField, Min(0.01f)] private float _duration = 0.8f;
		[SerializeField] private LocalizedString _lockedText;

		void IEntityBind.Bind(Entity entity, World world)
		{
			world.GetStash<Door>().Set(entity, new Door
			{
				Leaf = transform,
				ClosedRotation = transform.localRotation,
				OpenAngle = _openAngle,
				Duration = _duration,
				LockedText = _lockedText
			});
		}

		void IEntityBind.Unbind(Entity entity, World world)
		{
			world.GetStash<Door>().Remove(entity);
		}
	}
}

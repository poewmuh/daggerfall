using Game.Application.Audio;
using Game.Gameplay.View;
using Scellecs.Morpeh;
using TriInspector;
using UnityEngine;

namespace Game.Gameplay.Mechanisms.Binds
{
	public sealed class DoorSoundsBind : MonoBehaviour, IEntityBind
	{
		[Required]
		[SerializeField] private SoundConfig _open;
		[Required]
		[SerializeField] private SoundConfig _close;
		[Required]
		[SerializeField] private SoundConfig _locked;

		void IEntityBind.Bind(Entity entity, World world)
		{
			world.GetStash<DoorSounds>().Set(entity, new DoorSounds
			{
				Open = _open,
				Close = _close,
				Locked = _locked
			});
		}

		void IEntityBind.Unbind(Entity entity, World world)
		{
			world.GetStash<DoorSounds>().Remove(entity);
		}
	}
}

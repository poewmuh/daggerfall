using Game.Application.Audio;
using Game.Gameplay.View;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Mechanisms.Binds
{
	public sealed class ActivationSoundsBind : MonoBehaviour, IEntityBind
	{
		[SerializeField] private SoundConfig _activated;
		[SerializeField] private SoundConfig _deactivated;

		void IEntityBind.Bind(Entity entity, World world)
		{
			world.GetStash<ActivationSounds>().Set(entity, new ActivationSounds
			{
				Source = transform,
				Activated = _activated,
				Deactivated = _deactivated
			});
		}

		void IEntityBind.Unbind(Entity entity, World world)
		{
			world.GetStash<ActivationSounds>().Remove(entity);
		}
	}
}

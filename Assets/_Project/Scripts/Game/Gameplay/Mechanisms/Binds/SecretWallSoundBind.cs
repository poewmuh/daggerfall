using Game.Application.Audio;
using Game.Gameplay.View;
using Scellecs.Morpeh;
using TriInspector;
using UnityEngine;

namespace Game.Gameplay.Mechanisms.Binds
{
	public sealed class SecretWallSoundBind : MonoBehaviour, IEntityBind
	{
		[Required]
		[SerializeField] private SoundConfig _lowering;

		void IEntityBind.Bind(Entity entity, World world)
		{
			world.GetStash<SecretWallSound>().Set(entity, new SecretWallSound { Lowering = _lowering });
		}

		void IEntityBind.Unbind(Entity entity, World world)
		{
			world.GetStash<SecretWallSound>().Remove(entity);
		}
	}
}

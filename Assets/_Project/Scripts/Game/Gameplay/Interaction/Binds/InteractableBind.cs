using Game.Gameplay.View;
using Scellecs.Morpeh;
using TriInspector;
using UnityEngine;

namespace Game.Gameplay.Interaction.Binds
{
	public sealed class InteractableBind : MonoBehaviour, IEntityBind
	{
		[Required]
		[SerializeField] private InteractionConfig _config;
		[Required]
		[SerializeField] private InteractionMarker _marker;

		void IEntityBind.Bind(Entity entity, World world)
		{
			world.GetStash<Interactable>().Set(entity, new Interactable
			{
				Root = transform,
				Marker = _marker,
				Config = _config
			});
		}

		void IEntityBind.Unbind(Entity entity, World world)
		{
			world.GetStash<Interactable>().Remove(entity);
		}
	}
}

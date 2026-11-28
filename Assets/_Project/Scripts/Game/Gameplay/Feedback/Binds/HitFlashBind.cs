using Game.Gameplay.View;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Feedback.Binds
{
	public sealed class HitFlashBind : MonoBehaviour, IEntityBind
	{
		[SerializeField] private SpriteRenderer _renderer;
		[SerializeField] private Color _flashColor = new(1f, 0.2f, 0.2f, 1f);
		[SerializeField, Min(0.01f)] private float _duration = 0.2f;

		void IEntityBind.Bind(Entity entity, World world)
		{
			world.GetStash<HitFlashView>().Set(entity, new HitFlashView
			{
				Renderer = _renderer,
				BaseColor = _renderer.color,
				FlashColor = _flashColor,
				Duration = _duration
			});
		}

		void IEntityBind.Unbind(Entity entity, World world)
		{
			var stash = world.GetStash<HitFlashView>();

			if (stash.Has(entity) && _renderer)
				_renderer.color = stash.Get(entity).BaseColor;

			stash.Remove(entity);
		}
	}
}

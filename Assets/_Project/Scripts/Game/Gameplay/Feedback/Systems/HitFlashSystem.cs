using System;
using Game.Gameplay.Damage;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Feedback.Systems
{
	public sealed class HitFlashSystem : ILateSystem
	{
		private Filter _filter;
		private Stash<HitFlashView> _flashStash;
		private Stash<DamageTaken> _damageTakenStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<HitFlashView>()
				.Build();

			_flashStash = World.GetStash<HitFlashView>();
			_damageTakenStash = World.GetStash<DamageTaken>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				ref var flash = ref _flashStash.Get(entity);

				if (!flash.Renderer)
					continue;

				if (_damageTakenStash.Has(entity))
					flash.TimeRemaining = flash.Duration;
				else if (flash.TimeRemaining > 0f)
					flash.TimeRemaining = Mathf.Max(0f, flash.TimeRemaining - deltaTime);
				else
					continue;

				var intensity = flash.Duration > 0f ? flash.TimeRemaining / flash.Duration : 0f;
				flash.Renderer.color = Color.Lerp(flash.BaseColor, flash.FlashColor, intensity);
			}
		}

		void IDisposable.Dispose() { }
	}
}

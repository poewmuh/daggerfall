using System;
using System.Collections.Generic;
using Scellecs.Morpeh;
using ViewComponent = Game.Gameplay.View.View;

namespace Game.Gameplay.Spawn.Systems
{
	public sealed class SceneEntitySpawnInitializer : IInitializer
	{
		private readonly IReadOnlyList<SceneEntityAuthoring> _authorings;

		public World World { get; set; }

		public SceneEntitySpawnInitializer(IReadOnlyList<SceneEntityAuthoring> authorings)
		{
			_authorings = authorings;
		}

		void IInitializer.OnAwake()
		{
			var viewStash = World.GetStash<ViewComponent>();

			foreach (var authoring in _authorings)
			{
				var entity = World.CreateEntity();
				var view = authoring.EntityInitializer;

				viewStash.Set(entity, new ViewComponent { Value = view });
				view.Bind(entity, World);
			}
		}

		void IDisposable.Dispose() { }
	}
}

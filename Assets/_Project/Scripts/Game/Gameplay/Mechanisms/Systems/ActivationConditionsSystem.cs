using System;
using Game.Gameplay.Common;
using Scellecs.Morpeh;

namespace Game.Gameplay.Mechanisms.Systems
{
	public sealed class ActivationConditionsSystem : ISystem
	{
		private Filter _filter;

		private Stash<ActivationConditions> _conditionsStash;
		private Stash<ConditionsMet> _conditionsMetStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<ActivationConditions>()
				.Build();

			_conditionsStash = World.GetStash<ActivationConditions>();
			_conditionsMetStash = World.GetStash<ConditionsMet>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				if (AreMet(_conditionsStash.Get(entity).Value))
					_conditionsMetStash.EnsureComponent(entity);
				else
					_conditionsMetStash.Remove(entity);
			}
		}

		private bool AreMet(IActivationCondition[] conditions)
		{
			foreach (var condition in conditions)
			{
				if (!condition.IsMet(World))
					return false;
			}

			return conditions.Length > 0;
		}

		void IDisposable.Dispose() { }
	}
}

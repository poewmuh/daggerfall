using System;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Damage.Systems
{
	public sealed class DamageApplySystem : ISystem
	{
		private Filter _filter;
		private Stash<DamageEvent> _eventStash;
		private Stash<Health> _healthStash;
		private Stash<Dead> _deadStash;
		private Stash<DamageTaken> _damageTakenStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<DamageEvent>()
				.Build();

			_eventStash = World.GetStash<DamageEvent>();
			_healthStash = World.GetStash<Health>();
			_deadStash = World.GetStash<Dead>();
			_damageTakenStash = World.GetStash<DamageTaken>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var damageEntity in _filter)
			{
				ref var damage = ref _eventStash.Get(damageEntity);
				var target = damage.Target;

				if (World.IsDisposed(target) || !_healthStash.Has(target) || _deadStash.Has(target))
					continue;

				ref var health = ref _healthStash.Get(target);
				var previous = health.Current;
				health.Current = Mathf.Max(0f, previous - damage.Amount);

				var applied = previous - health.Current;

				if (applied > 0f)
					RegisterDamageTaken(target, applied, damage.Direction);
			}
		}

		private void RegisterDamageTaken(Entity target, float amount, Vector3 direction)
		{
			if (_damageTakenStash.Has(target))
			{
				ref var taken = ref _damageTakenStash.Get(target);
				taken.Amount += amount;
				taken.Direction = direction;
				return;
			}

			_damageTakenStash.Set(target, new DamageTaken { Amount = amount, Direction = direction });
		}

		void IDisposable.Dispose() { }
	}
}

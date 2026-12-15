using System;
using Game.Gameplay.Mechanisms;
using MessagePipe;
using Scellecs.Morpeh;

namespace Game.Gameplay.Objectives.Systems
{
	public sealed class BonfireObjectiveSystem : ISystem
	{
		private readonly IPublisher<BonfireProgressMessage> _progressPublisher;

		private Filter _objectives;
		private Filter _bonfires;

		private Stash<BonfireObjective> _objectiveStash;
		private Stash<Activated> _activatedStash;

		public World World { get; set; }

		public BonfireObjectiveSystem(IPublisher<BonfireProgressMessage> progressPublisher)
		{
			_progressPublisher = progressPublisher;
		}

		void IInitializer.OnAwake()
		{
			_objectives = World.Filter
				.With<BonfireObjective>()
				.Without<Activated>()
				.Build();

			_bonfires = World.Filter
				.With<Bonfire>()
				.Build();

			_objectiveStash = World.GetStash<BonfireObjective>();
			_activatedStash = World.GetStash<Activated>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _objectives)
			{
				ref var objective = ref _objectiveStash.Get(entity);
				var (lit, total) = CountBonfires();

				if (objective.Lit == lit)
					continue;

				objective.Lit = lit;
				_progressPublisher.Publish(new BonfireProgressMessage(lit, total));

				if (lit == total)
					_activatedStash.Set(entity);
			}
		}

		private (int Lit, int Total) CountBonfires()
		{
			var lit = 0;
			var total = 0;

			foreach (var bonfire in _bonfires)
			{
				total++;

				if (_activatedStash.Has(bonfire))
					lit++;
			}

			return (lit, total);
		}

		void IDisposable.Dispose() { }
	}
}

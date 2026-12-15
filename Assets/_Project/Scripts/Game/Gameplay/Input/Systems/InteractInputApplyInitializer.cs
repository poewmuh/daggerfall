using System;
using Game.Application.InputSystem;
using Game.Application.InputSystem.InputActions;
using Game.Gameplay.Interaction;
using R3;
using Scellecs.Morpeh;

namespace Game.Gameplay.Input.Systems
{
	public sealed class InteractInputApplyInitializer : IInitializer
	{
		private readonly IInputSystem _inputSystem;
		private readonly CompositeDisposable _disposables = new();

		private Filter _filter;
		private Stash<InteractRequest> _requestStash;

		public World World { get; set; }

		public InteractInputApplyInitializer(IInputSystem inputSystem)
		{
			_inputSystem = inputSystem;
		}

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<PlayerControlled>()
				.Build();

			_requestStash = World.GetStash<InteractRequest>();

			_inputSystem.InputEvents.OnInteract.Subscribe(OnInteract).AddTo(_disposables);
		}

		private void OnInteract(InputActionData data)
		{
			foreach (var entity in _filter)
			{
				_requestStash.Set(entity);
			}
		}

		void IDisposable.Dispose()
		{
			_disposables.Dispose();
		}
	}
}

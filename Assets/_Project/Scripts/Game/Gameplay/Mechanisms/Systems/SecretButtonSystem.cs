using System;
using Game.Gameplay.Interaction;
using Scellecs.Morpeh;

namespace Game.Gameplay.Mechanisms.Systems
{
	public sealed class SecretButtonSystem : ISystem
	{
		private Filter _filter;

		private Stash<SecretButton> _buttonStash;
		private Stash<Activated> _activatedStash;
		private Stash<InteractionDisabled> _disabledStash;
		private Stash<PoseMotion> _motionStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<SecretButton>()
				.With<Interacted>()
				.Without<Activated>()
				.Build();

			_buttonStash = World.GetStash<SecretButton>();
			_activatedStash = World.GetStash<Activated>();
			_disabledStash = World.GetStash<InteractionDisabled>();
			_motionStash = World.GetStash<PoseMotion>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				ref var button = ref _buttonStash.Get(entity);

				_activatedStash.Set(entity);
				_disabledStash.Set(entity);
				_motionStash.Play(entity, button.Button, button.PressedPose, button.Duration);
			}
		}

		void IDisposable.Dispose() { }
	}
}

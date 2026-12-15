using System;
using Game.Gameplay.Movement;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Grounding.Systems
{
	public sealed class GroundProbeSystem : IFixedSystem
	{
		private const float SurfaceProbeHeight = 0.05f;

		private Filter _filter;

		private Stash<GroundProbe> _probeStash;
		private Stash<RigidbodyComponent> _rigidbodyStash;
		private Stash<Grounded> _groundedStash;

		public World World { get; set; }

		void IInitializer.OnAwake()
		{
			_filter = World.Filter
				.With<GroundProbe>()
				.With<RigidbodyComponent>()
				.Build();

			_probeStash = World.GetStash<GroundProbe>();
			_rigidbodyStash = World.GetStash<RigidbodyComponent>();
			_groundedStash = World.GetStash<Grounded>();
		}

		void ISystem.OnUpdate(float deltaTime)
		{
			foreach (var entity in _filter)
			{
				ref var probe = ref _probeStash.Get(entity);
				var rigidbody = _rigidbodyStash.Get(entity).Value;

				var reach = _groundedStash.Has(entity)
					? probe.SnapDistance
					: Mathf.Max(0f, -rigidbody.linearVelocity.y * deltaTime);

				if (TryFindGround(rigidbody.position, in probe, reach, out var offset))
					_groundedStash.Set(entity, new Grounded { Offset = offset });
				else
					_groundedStash.Remove(entity);
			}
		}

		private static bool TryFindGround(Vector3 feet, in GroundProbe probe, float reach, out float offset)
		{
			offset = 0f;

			var origin = feet + Vector3.up * (probe.StepHeight + probe.Radius);
			var distance = probe.StepHeight + reach;

			if (!Physics.SphereCast(origin, probe.Radius, Vector3.down, out var hit, distance, probe.Mask, QueryTriggerInteraction.Ignore))
				return false;

			offset = probe.StepHeight - hit.distance;

			return GetSurfaceNormal(in hit, probe.Mask).y >= probe.MinGroundNormalY;
		}

		private static Vector3 GetSurfaceNormal(in RaycastHit contact, LayerMask mask)
		{
			var origin = contact.point + Vector3.up * SurfaceProbeHeight;

			return Physics.Raycast(origin, Vector3.down, out var surface, SurfaceProbeHeight * 2f, mask, QueryTriggerInteraction.Ignore)
				? surface.normal
				: contact.normal;
		}

		void IDisposable.Dispose() { }
	}
}

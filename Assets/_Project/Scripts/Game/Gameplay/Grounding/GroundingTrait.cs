using System;
using Game.Gameplay.Agent;
using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Grounding
{
	[Serializable]
	public sealed class GroundingTrait : IAgentTrait
	{
		[SerializeField, Min(0.01f)] private float _probeRadius = 0.25f;
		[SerializeField, Min(0f)] private float _stepHeight = 0.35f;
		[SerializeField, Min(0f)] private float _snapDistance = 0.5f;
		[SerializeField, Range(0f, 89f)] private float _maxSlope = 50f;
		[SerializeField, Min(0.02f)] private float _smoothTime = 0.04f;
		[SerializeField] private LayerMask _mask = Physics.DefaultRaycastLayers;

		public void Install(Entity entity, World world)
		{
			world.GetStash<GroundProbe>().Set(entity, new GroundProbe
			{
				Radius = _probeRadius,
				StepHeight = _stepHeight,
				SnapDistance = _snapDistance,
				MinGroundNormalY = Mathf.Cos(_maxSlope * Mathf.Deg2Rad),
				SmoothTime = _smoothTime,
				Mask = _mask
			});
		}
	}
}

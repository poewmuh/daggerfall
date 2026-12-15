using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Grounding
{
	public struct GroundProbe : IComponent
	{
		public float Radius;
		public float StepHeight;
		public float SnapDistance;
		public float MinGroundNormalY;
		public float SmoothTime;
		public LayerMask Mask;
	}

	public struct Grounded : IComponent
	{
		public float Offset;
	}
}

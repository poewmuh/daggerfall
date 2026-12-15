using Scellecs.Morpeh;
using UnityEngine;

namespace Game.Gameplay.Objectives
{
	public struct Bonfire : IComponent
	{
		public GameObject Fire;
	}

	public struct BonfireObjective : IComponent
	{
		public int Lit;
	}

	public struct LevelExit : IComponent
	{
		public Transform Zone;
		public Vector3 HalfSize;
	}

	public struct LevelExitReached : IComponent { }
}

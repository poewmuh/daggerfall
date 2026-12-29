using Scellecs.Morpeh;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Gameplay.Mechanisms
{
	public struct Activated : IComponent { }

	public struct ActivationConditions : IComponent
	{
		public IActivationCondition[] Value;
	}

	public struct ConditionsMet : IComponent { }

	public struct Door : IComponent
	{
		public Transform Leaf;
		public Quaternion ClosedRotation;
		public float OpenAngle;
		public float Duration;
		public LocalizedString LockedText;
	}

	public struct DoorOpen : IComponent { }

	public struct DoorLocked : IComponent { }

	public struct DoorOpenRequest : IComponent { }

	public struct DoorCloseRequest : IComponent { }

	public struct Lever : IComponent
	{
		public Transform Stick;
		public Pose OffPose;
		public Pose OnPose;
		public float Duration;
	}

	public struct SecretButton : IComponent
	{
		public Transform Button;
		public Pose PressedPose;
		public float Duration;
	}

	public struct SecretWall : IComponent
	{
		public Transform Wall;
		public Pose LoweredPose;
		public float Duration;
	}

	public struct SecretWallLowered : IComponent { }

	public struct MovingPlatform : IComponent
	{
		public Transform Platform;
		public Pose LoweredPose;
		public Pose RaisedPose;
		public float Duration;
	}

	public struct PlatformRaised : IComponent { }

	public struct PoseMotion : IComponent
	{
		public Transform Target;
		public Pose From;
		public Pose To;
		public float Duration;
		public float Elapsed;
	}
}

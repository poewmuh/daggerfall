using System;

namespace Game.Gameplay.Combat
{
	public readonly struct WeaponPresentationMessage : IEquatable<WeaponPresentationMessage>
	{
		public WeaponPresentation Presentation { get; }
		public WeaponActionPhase Phase { get; }
		public float PhaseProgress { get; }
		public float Charge { get; }

		public WeaponPresentationMessage(WeaponPresentation presentation, WeaponActionPhase phase, float phaseProgress, float charge)
		{
			Presentation = presentation;
			Phase = phase;
			PhaseProgress = phaseProgress;
			Charge = charge;
		}

		public bool Equals(WeaponPresentationMessage other)
		{
			return Presentation == other.Presentation
				&& Phase == other.Phase
				&& PhaseProgress.Equals(other.PhaseProgress)
				&& Charge.Equals(other.Charge);
		}

		public override bool Equals(object obj) => obj is WeaponPresentationMessage other && Equals(other);

		public override int GetHashCode() => HashCode.Combine(Presentation, (int)Phase, PhaseProgress, Charge);
	}
}

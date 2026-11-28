namespace Game.Gameplay.Feedback
{
	public readonly struct PlayerHealthMessage
	{
		public float Current { get; }
		public float Max { get; }
		public float Normalized => Max > 0f ? Current / Max : 0f;

		public PlayerHealthMessage(float current, float max)
		{
			Current = current;
			Max = max;
		}
	}

	public readonly struct PlayerDamagedMessage
	{
		public float Amount { get; }
		public float NormalizedAmount { get; }

		public PlayerDamagedMessage(float amount, float normalizedAmount)
		{
			Amount = amount;
			NormalizedAmount = normalizedAmount;
		}
	}
}

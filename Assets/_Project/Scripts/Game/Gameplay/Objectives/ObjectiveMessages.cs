namespace Game.Gameplay.Objectives
{
	public readonly struct BonfireProgressMessage
	{
		public int Lit { get; }
		public int Total { get; }

		public BonfireProgressMessage(int lit, int total)
		{
			Lit = lit;
			Total = total;
		}
	}

	public readonly struct LevelCompletedMessage { }
}

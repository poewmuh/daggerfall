using Scellecs.Morpeh;

namespace Game.Gameplay.Mechanisms
{
	public interface IActivationCondition
	{
		bool IsMet(World world);
	}
}

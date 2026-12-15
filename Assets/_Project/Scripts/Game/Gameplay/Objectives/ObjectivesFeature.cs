using Game.Gameplay.Objectives.Systems;
using MessagePipe;
using Scellecs.Morpeh;

namespace Game.Gameplay.Objectives
{
	public static class ObjectivesFeature
	{
		public static SystemsGroup Create(
			World world,
			IPublisher<BonfireProgressMessage> progressPublisher,
			IPublisher<LevelCompletedMessage> completedPublisher)
		{
			var group = world.CreateSystemsGroup();

			group.AddSystem(new BonfireIgniteSystem());
			group.AddSystem(new BonfireObjectiveSystem(progressPublisher));
			group.AddSystem(new LevelExitSystem(completedPublisher));

			return group;
		}
	}
}

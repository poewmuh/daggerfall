using Game.Gameplay.Feedback.Systems;
using MessagePipe;
using Scellecs.Morpeh;

namespace Game.Gameplay.Feedback
{
	public static class FeedbackFeature
	{
		public static SystemsGroup Create(
			World world,
			IPublisher<PlayerHealthMessage> healthPublisher,
			IPublisher<PlayerDamagedMessage> damagedPublisher)
		{
			var group = world.CreateSystemsGroup();

			group.AddSystem(new PlayerHealthNotifySystem(healthPublisher));
			group.AddSystem(new PlayerDamageNotifySystem(damagedPublisher));
			group.AddSystem(new HitFlashSystem());

			return group;
		}
	}
}

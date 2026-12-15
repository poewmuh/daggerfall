using Cysharp.Threading.Tasks;
using Game.Application.Asset;
using Game.Application.Audio;
using Game.Application.InputSystem;
using Game.Gameplay;
using Game.Gameplay.AI;
using Game.Gameplay.Agent;
using Game.Gameplay.Combat;
using Game.Gameplay.Damage;
using Game.Gameplay.Dash;
using Game.Gameplay.Feedback;
using Game.Gameplay.Destroy;
using Game.Gameplay.Footsteps;
using Game.Gameplay.Grounding;
using Game.Gameplay.Input;
using Game.Gameplay.Interaction;
using Game.Gameplay.Mechanisms;
using Game.Gameplay.Movement;
using Game.Gameplay.Navigation;
using Game.Gameplay.Objectives;
using Game.Gameplay.Perception;
using Game.Gameplay.Spawn;
using Game.Gameplay.Subtitles;
using Game.Gameplay.View;
using MessagePipe;
using R3;
using Scellecs.Morpeh;
using UnityEngine;
using VContainer;

namespace Game.Application.EntryPoints
{
    public class GameplayEntry : SceneEntryPoint
    {
	    [Inject] private IInputSystem _inputSystem;
	    [Inject] private IAssetLoader _assetLoader;
	    [Inject] private IAudioSystem _audioSystem;
	    [Inject] private Camera _camera;
	    [Inject] private IPublisher<WeaponPresentationMessage> _weaponPresentationPublisher;
	    [Inject] private IPublisher<PlayerDiedMessage> _playerDiedPublisher;
	    [Inject] private ISubscriber<PlayerDiedMessage> _playerDiedSubscriber;
	    [Inject] private IPublisher<PlayerHealthMessage> _playerHealthPublisher;
	    [Inject] private IPublisher<PlayerDamagedMessage> _playerDamagedPublisher;
	    [Inject] private IPublisher<SubtitleMessage> _subtitlePublisher;
	    [Inject] private IPublisher<BonfireProgressMessage> _bonfireProgressPublisher;
	    [Inject] private IPublisher<LevelCompletedMessage> _levelCompletedPublisher;
	    [Inject] private ISubscriber<LevelCompletedMessage> _levelCompletedSubscriber;
	    
        [SerializeField] private AgentConfig _playerConfig;
        [SerializeField] private SoundConfig _ambient;

        private World _world;

        protected override void Initialize()
        {
	        base.Initialize();

	        _world = World.Create();
	        _world.UpdateByUnity = true;

	        var sceneAgents = FindObjectsByType<AgentAuthoring>(FindObjectsSortMode.None);
	        var sceneEntities = FindObjectsByType<SceneEntityAuthoring>(FindObjectsSortMode.None);
	        
	        _world.AddSystemsGroup(GameplayOrder.Spawn, SpawnFeature.Create(_world, _playerConfig, Vector3.zero, sceneAgents, sceneEntities));
	        _world.AddSystemsGroup(GameplayOrder.View, ViewFeature.Create(_world, _assetLoader, _camera));
	        _world.AddSystemsGroup(GameplayOrder.Input, InputFeature.Create(_world, _inputSystem));
	        _world.AddSystemsGroup(GameplayOrder.Perception, PerceptionFeature.Create(_world));
	        _world.AddSystemsGroup(GameplayOrder.Ai, AiFeature.Create(_world));
	        _world.AddSystemsGroup(GameplayOrder.Navigation, NavigationFeature.Create(_world));
	        
	        _world.AddSystemsGroup(GameplayOrder.VelocityReset, VelocityFeature.CreateReset(_world));
	        _world.AddSystemsGroup(GameplayOrder.Dash, DashFeature.Create(_world));
	        _world.AddSystemsGroup(GameplayOrder.Movement, MovementFeature.Create(_world, _camera));
	        _world.AddSystemsGroup(GameplayOrder.Grounding, GroundingFeature.Create(_world));
	        _world.AddSystemsGroup(GameplayOrder.VelocityApply, VelocityFeature.CreateApply(_world));
	        
	        _world.AddSystemsGroup(GameplayOrder.Combat, CombatFeature.Create(_world, _camera, _weaponPresentationPublisher));
	        _world.AddSystemsGroup(GameplayOrder.Interaction, InteractionFeature.Create(_world, _camera));
	        _world.AddSystemsGroup(GameplayOrder.Objectives, ObjectivesFeature.Create(_world, _bonfireProgressPublisher, _levelCompletedPublisher));
	        _world.AddSystemsGroup(GameplayOrder.Mechanisms, MechanismsFeature.Create(_world, _audioSystem, _subtitlePublisher));
	        _world.AddSystemsGroup(GameplayOrder.Damage, DamageFeature.Create(_world, _playerDiedPublisher));
	        _world.AddSystemsGroup(GameplayOrder.Feedback, FeedbackFeature.Create(_world, _playerHealthPublisher, _playerDamagedPublisher));
	        _world.AddSystemsGroup(GameplayOrder.Footsteps, FootstepsFeature.Create(_world, _audioSystem));
	        
	        _world.AddSystemsGroup(GameplayOrder.Destroy, DestroyFeature.Create(_world));

	        _playerDiedSubscriber.Subscribe(OnPlayerDied).AddTo(this);
	        _levelCompletedSubscriber.Subscribe(OnLevelCompleted).AddTo(this);

	        _audioSystem.PlayAmbient(_ambient);
        }

        private void OnPlayerDied(PlayerDiedMessage message)
        {
	        _sceneSystem.ReloadGameplay().Forget();
        }

        private void OnLevelCompleted(LevelCompletedMessage message)
        {
	        _sceneSystem.LoadMainMenu().Forget();
        }

        protected override void OnDestroy()
        {
	        _audioSystem.StopAllAmbient();
	        _world?.Dispose();
	        _world = null;
	        base.OnDestroy();
        }
    }
}

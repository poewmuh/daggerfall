using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Game.Application.GUI.OverlaySystem;
using Game.Application.Scene;
using R3;
using UnityEngine;
using VContainer;

namespace Game.Application.EntryPoints
{
    public class SceneEntryPoint : MonoBehaviour
    {
        [SerializeField] private List<OverlayType> _usingOverlays;
        
        [Inject] private IOverlaySystem _overlaySystem;
        [Inject] protected ISceneSystem _sceneSystem;

        private readonly CompositeDisposable _overlayLeases = new();

        private async UniTaskVoid Start()
        {
            await _sceneSystem.WaitUntilLoaded(destroyCancellationToken);
            Initialize();
        }

        protected virtual void Initialize()
        {
            foreach (var overlayType in _usingOverlays)
            {
                _overlayLeases.Add(_overlaySystem.CreateOverlay(overlayType));
            }
        }

        protected virtual void OnDestroy()
        {
            _overlayLeases.Dispose();
        }
    }
}

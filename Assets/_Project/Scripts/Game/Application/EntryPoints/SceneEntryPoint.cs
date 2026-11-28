using System.Collections.Generic;
using Game.Application.GUI.OverlaySystem;
using R3;
using UnityEngine;
using VContainer;

namespace Game.Application.EntryPoints
{
    public class SceneEntryPoint : MonoBehaviour
    {
        [SerializeField] private List<OverlayType> _usingOverlays;
        
        [Inject] private IOverlaySystem _overlaySystem;

        private readonly CompositeDisposable _overlayLeases = new();

        private void Start()
        {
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

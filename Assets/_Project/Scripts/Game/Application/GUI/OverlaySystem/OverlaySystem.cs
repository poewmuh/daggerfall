using System;
using System.Collections.Generic;
using Game.Application.Asset;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Object = UnityEngine.Object;

namespace Game.Application.GUI.OverlaySystem
{
    public class OverlaySystem : IInitializable, IOverlaySystem, IDisposable
    {
        [Inject] private IGUISystem _guiSystem;
        [Inject] private IAssetLoader _assetLoader;
        [Inject] private IObjectResolver _objectResolver;

        private Transform _overlaysParent;
        private readonly Dictionary<string, OverlayEntry> _overlays = new();

        void IInitializable.Initialize()
        {
            _overlaysParent = _guiSystem.Canvas.CreateContainer("OverlaysGUI");
        }

        IDisposable IOverlaySystem.CreateOverlay(OverlayType type)
        {
            return Acquire(type.ToString());
        }

        private IDisposable Acquire(string key)
        {
            if (!_overlays.TryGetValue(key, out var entry))
            {
                var prefab = _assetLoader.LoadImmediate<GameObject>(key);
                entry = new OverlayEntry(_objectResolver.Instantiate(prefab, _overlaysParent));
                _overlays[key] = entry;
            }

            entry.References++;
            return new OverlayLease(this, key, entry);
        }

        private void Release(string key, OverlayEntry entry)
        {
            if (!_overlays.TryGetValue(key, out var current) || current != entry)
                return;

            if (--entry.References > 0)
                return;

            _overlays.Remove(key);
            DestroyEntry(key, entry);
        }

        private void DestroyEntry(string key, OverlayEntry entry)
        {
            if (entry.Instance)
                Object.Destroy(entry.Instance);

            _assetLoader.Release(key);
        }

        void IDisposable.Dispose()
        {
            foreach (var (key, entry) in _overlays)
            {
                DestroyEntry(key, entry);
            }

            _overlays.Clear();
        }

        private sealed class OverlayEntry
        {
            public readonly GameObject Instance;
            public int References;

            public OverlayEntry(GameObject instance)
            {
                Instance = instance;
            }
        }

        private sealed class OverlayLease : IDisposable
        {
            private OverlaySystem _owner;
            private readonly string _key;
            private readonly OverlayEntry _entry;

            public OverlayLease(OverlaySystem owner, string key, OverlayEntry entry)
            {
                _owner = owner;
                _key = key;
                _entry = entry;
            }

            public void Dispose()
            {
                if (_owner == null)
                    return;

                _owner.Release(_key, _entry);
                _owner = null;
            }
        }
    }
}

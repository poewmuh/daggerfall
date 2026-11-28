using System;

namespace Game.Application.GUI.OverlaySystem
{
    public interface IOverlaySystem
    {
        IDisposable CreateOverlay(OverlayType type);
    }
}

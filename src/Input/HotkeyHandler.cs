using TLDHead.Config;

namespace TLDHead.Input
{
    /// <summary>
    /// Polls Unity Input each frame and fires callbacks for mod hotkeys.
    /// Call <see cref="Update"/> once per frame from a MonoBehaviour.
    /// </summary>
    public sealed class HotkeyHandler
    {
        private readonly ModConfig _cfg;
        private readonly System.Action _onToggle;
        private readonly System.Action _onRecenter;

        public HotkeyHandler(ModConfig cfg, System.Action onToggle, System.Action onRecenter)
        {
            _cfg        = cfg;
            _onToggle   = onToggle;
            _onRecenter = onRecenter;
        }

        public void Update()
        {
            if (_cfg.ToggleKey.Value.IsDown())
                _onToggle();

            if (_cfg.RecenterKey.Value.IsDown())
                _onRecenter();
        }
    }
}

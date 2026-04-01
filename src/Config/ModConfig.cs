using BepInEx.Configuration;

namespace TLDHead.Config
{
    /// <summary>
    /// All user-facing settings. Serialised automatically to
    /// BepInEx/config/TLDHead.cfg; editable live without restarting the game.
    /// </summary>
    public sealed class ModConfig
    {
        // ── Connection ──────────────────────────────────────────────────────
        public ConfigEntry<int> Port { get; }

        // ── Feature flags ───────────────────────────────────────────────────
        public ConfigEntry<bool> Enabled { get; }

        // ── Bone targeting ──────────────────────────────────────────────────
        /// <summary>
        /// Name of the head bone Transform in the player hierarchy.
        /// Enable DebugLogBones to discover the correct value.
        /// </summary>
        public ConfigEntry<string> BoneName { get; }
        public ConfigEntry<bool> DebugLogBones { get; }

        // ── Sensitivity ─────────────────────────────────────────────────────
        public ConfigEntry<float> GlobalSensitivity { get; }
        public AxisConfig YawAxis { get; }
        public AxisConfig PitchAxis { get; }
        public AxisConfig RollAxis { get; }

        // ── Axis locks ──────────────────────────────────────────────────────
        public ConfigEntry<bool> LockYaw   { get; }
        public ConfigEntry<bool> LockPitch { get; }
        public ConfigEntry<bool> LockRoll  { get; }

        // ── Smoothing ───────────────────────────────────────────────────────
        /// <summary>Slerp factor per frame (0 = frozen, 1 = instant).</summary>
        public ConfigEntry<float> Smoothing { get; }

        // ── Hotkeys ─────────────────────────────────────────────────────────
        public ConfigEntry<KeyboardShortcut> ToggleKey   { get; }
        public ConfigEntry<KeyboardShortcut> RecenterKey { get; }

        public ModConfig(ConfigFile cfg)
        {
            Port = cfg.Bind(
                "Connection", "Port", 4242,
                "UDP port AITrack is broadcasting on (default: 4242).");

            Enabled = cfg.Bind(
                "General", "Enabled", true,
                "Master on/off switch. Also toggled at runtime via ToggleKey.");

            BoneName = cfg.Bind(
                "Bone", "BoneName", "Head",
                "Exact name of the head bone Transform in the player hierarchy. " +
                "Set DebugLogBones=true to print all bone names to the BepInEx log.");

            DebugLogBones = cfg.Bind(
                "Bone", "DebugLogBones", false,
                "When true, logs every Transform name in the player hierarchy once on load. " +
                "Use this to find the correct BoneName value.");

            GlobalSensitivity = cfg.Bind(
                "Sensitivity", "GlobalMultiplier", 1.0f,
                new ConfigDescription("Global multiplier applied to all rotation axes.",
                    new AcceptableValueRange<float>(0.1f, 5f)));

            YawAxis   = new AxisConfig(cfg, "Yaw",   90f, 180f, 1.5f);
            PitchAxis = new AxisConfig(cfg, "Pitch", 90f,  90f, 1.0f);
            RollAxis  = new AxisConfig(cfg, "Roll",  90f,  90f, 1.0f);

            LockYaw   = cfg.Bind("AxisLocks", "LockYaw",   false, "Disable yaw (left/right) tracking.");
            LockPitch = cfg.Bind("AxisLocks", "LockPitch", false, "Disable pitch (up/down) tracking.");
            LockRoll  = cfg.Bind("AxisLocks", "LockRoll",  false, "Disable roll (tilt) tracking.");

            Smoothing = cfg.Bind(
                "Smoothing", "Factor", 0.15f,
                new ConfigDescription("Slerp factor applied each frame. Lower = smoother but more lag.",
                    new AcceptableValueRange<float>(0.01f, 1f)));

            ToggleKey = cfg.Bind(
                "Hotkeys", "Toggle", new KeyboardShortcut(UnityEngine.KeyCode.F9),
                "Press to enable/disable head tracking at runtime.");

            RecenterKey = cfg.Bind(
                "Hotkeys", "Recenter", new KeyboardShortcut(UnityEngine.KeyCode.F10),
                "Press to reset the neutral/centre pose.");
        }
    }
}

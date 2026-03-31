using BepInEx;
using BepInEx.Logging;
using TLDHead.Config;
using TLDHead.Tracking;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TLDHead
{
    [BepInPlugin(PluginInfo.GUID, PluginInfo.Name, PluginInfo.Version)]
    public sealed class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource Log { get; private set; } = null!;

        private ModConfig _cfg = null!;
        private OpenTrackReceiver _receiver = null!;
        private HeadController? _controller;

        private void Awake()
        {
            Log = base.Logger;

            _cfg      = new ModConfig(Config);
            _receiver = new OpenTrackReceiver(Log);
            _receiver.Start(_cfg.Port.Value);

            SceneManager.sceneLoaded += OnSceneLoaded;

            Log.LogInfo($"[TLDHead] v{PluginInfo.Version} loaded. " +
                        $"Listening on UDP :{_cfg.Port.Value} | " +
                        $"Toggle: {_cfg.ToggleKey.Value} | Recenter: {_cfg.RecenterKey.Value}");
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            _receiver.Stop();
        }

        // ── Scene handling ────────────────────────────────────────────────────

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            // Destroy any previous controller from a prior scene.
            if (_controller != null)
            {
                Destroy(_controller.gameObject.GetComponent<HeadController>());
                _controller = null;
            }

            // TODO: Replace "Player" with the confirmed player GameObject name/path.
            // Enable DebugLogBones in TLDHead.cfg to discover bone names.
            GameObject? player = GameObject.Find("Player");
            if (player == null)
            {
                Log.LogWarning($"[TLDHead] No 'Player' GameObject in scene '{scene.name}'. " +
                               "Update Plugin.cs with the correct player object name once found.");
                return;
            }

            _controller = player.AddComponent<HeadController>();
            _controller.Init(_cfg, _receiver);
            Log.LogInfo($"[TLDHead] HeadController attached to '{player.name}' in scene '{scene.name}'.");
        }
    }

    internal static class PluginInfo
    {
        public const string GUID    = "com.tldhead.mod";
        public const string Name    = "TLDHead";
        public const string Version = "1.0.0";
    }
}

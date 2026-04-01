using System.Text;
using TLDHead.Config;
using TLDHead.Input;
using TLDHead.Tracking;
using UnityEngine;

namespace TLDHead
{
    /// <summary>
    /// MonoBehaviour injected onto the player GameObject at runtime.
    /// Reads tracking data from <see cref="OpenTrackReceiver"/> and applies it
    /// to the head bone each LateUpdate (runs after Unity's Animator).
    /// </summary>
    public sealed class HeadController : MonoBehaviour
    {
        private ModConfig? _cfg;
        private OpenTrackReceiver? _receiver;
        private HotkeyHandler? _hotkeys;

        private Transform? _headBone;
        private Quaternion _neutralRotation;
        private Quaternion _smoothed = Quaternion.identity;
        private bool _bonesLogged;

        // ── Lifecycle ─────────────────────────────────────────────────────────

        public void Init(ModConfig cfg, OpenTrackReceiver receiver)
        {
            _cfg      = cfg;
            _receiver = receiver;
            _hotkeys  = new HotkeyHandler(cfg,
                onToggle:  () => cfg.Enabled.Value = !cfg.Enabled.Value,
                onRecenter: Recenter);
        }

        private void Start()
        {
            FindHeadBone();
        }

        private void LateUpdate()
        {
            if (_cfg == null || _receiver == null) return;

            _hotkeys!.Update();

            if (!_cfg.Enabled.Value || _headBone == null) return;

            TrackingData data = _receiver.Latest;
            ApplyTracking(data);
        }

        // ── Public API ────────────────────────────────────────────────────────

        /// <summary>Captures the current bone rotation as the neutral/"centre" pose.</summary>
        public void Recenter()
        {
            if (_headBone != null)
                _neutralRotation = _headBone.localRotation;
        }

        // ── Private ───────────────────────────────────────────────────────────

        private void FindHeadBone()
        {
            string boneName = _cfg!.BoneName.Value;

            _headBone = FindTransformRecursive(transform, boneName);

            if (_headBone == null)
            {
                Plugin.Log.LogWarning(
                    $"[TLDHead] Head bone '{boneName}' not found on {gameObject.name}. " +
                    "Set BoneName in TLDHead.cfg, then enable DebugLogBones to list all bones.");
            }
            else
            {
                _neutralRotation = _headBone.localRotation;
                Plugin.Log.LogInfo($"[TLDHead] Tracking bone: {_headBone.name}");
            }

            if (_cfg.DebugLogBones.Value && !_bonesLogged)
            {
                _bonesLogged = true;
                LogAllBones(transform);
            }
        }

        private void ApplyTracking(TrackingData data)
        {
            float glob = _cfg!.GlobalSensitivity.Value;
            float yaw   = _cfg.LockYaw.Value   ? 0f : _cfg.YawAxis.Evaluate((float)data.Yaw, glob);
            float pitch = _cfg.LockPitch.Value ? 0f : _cfg.PitchAxis.Evaluate((float)data.Pitch, glob);
            float roll  = _cfg.LockRoll.Value  ? 0f : _cfg.RollAxis.Evaluate((float)data.Roll, glob);

            // Build target rotation as an offset from the neutral pose.
            // Euler order: yaw (Y) → pitch (X) → roll (Z)
            Quaternion offset = Quaternion.Euler(-pitch, yaw, -roll);
            Quaternion target = _neutralRotation * offset;

            _smoothed = Quaternion.Slerp(_smoothed, target, _cfg.Smoothing.Value);
            _headBone!.localRotation = _smoothed;
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private static Transform? FindTransformRecursive(Transform root, string name)
        {
            if (root.name == name) return root;
            foreach (Transform child in root)
            {
                Transform? found = FindTransformRecursive(child, name);
                if (found != null) return found;
            }
            return null;
        }

        private static void LogAllBones(Transform root)
        {
            var sb = new StringBuilder("[TLDHead] Bone hierarchy:\n");
            LogBone(root, 0, sb);
            Plugin.Log.LogInfo(sb.ToString());
        }

        private static void LogBone(Transform t, int depth, StringBuilder sb)
        {
            sb.AppendLine($"{new string(' ', depth * 2)}{t.name}");
            foreach (Transform child in t)
                LogBone(child, depth + 1, sb);
        }
    }
}

using BepInEx.Configuration;
using UnityEngine;

namespace TLDHead.Config
{
    public sealed class AxisConfig
    {
        public ConfigEntry<float> MaxInput { get; }
        public ConfigEntry<float> MaxOutput { get; }
        public ConfigEntry<float> Exponent { get; }

        public AxisConfig(ConfigFile cfg, string axisName, float defMaxIn, float defMaxOut, float defExp)
        {
            MaxInput = cfg.Bind(
                $"Sensitivity.{axisName}", "MaxInput", defMaxIn,
                $"Real-world degrees that maps to maximum in-game rotation for {axisName}.");

            MaxOutput = cfg.Bind(
                $"Sensitivity.{axisName}", "MaxOutput", defMaxOut,
                $"Maximum in-game rotation in degrees for {axisName}.");

            Exponent = cfg.Bind(
                $"Sensitivity.{axisName}", "Exponent", defExp,
                $"Power exponent for {axisName} curve. 1 = linear, >1 = slower near centre.");
        }

        public float Evaluate(float input, float globalSens)
        {
            float absIn = Mathf.Abs(input);
            float normalizedIn = Mathf.Clamp01(absIn / MaxInput.Value);
            float curveVal = Mathf.Pow(normalizedIn, Exponent.Value);
            return Mathf.Sign(input) * curveVal * MaxOutput.Value * globalSens;
        }
    }
}

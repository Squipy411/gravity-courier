using System.Collections.Generic;
using UnityEngine;

namespace GravityCourier
{
    public static class MaterialLibrary
    {
        private static readonly Dictionary<string, Material> Materials = new Dictionary<string, Material>();

        public static Material Get(string key)
        {
            if (Materials.TryGetValue(key, out Material material))
            {
                return material;
            }

            material = Create(key);
            Materials[key] = material;
            return material;
        }

        private static Material Create(string key)
        {
            Shader shader = Shader.Find("Standard");
            var material = new Material(shader != null ? shader : Shader.Find("Diffuse"));
            material.name = "GC_" + key;

            Color color = Palette(key);
            material.color = color;
            if (key.Contains("Glow") || key.Contains("Core") || key.Contains("Gate") || key.Contains("Laser") || key.Contains("Storm") || key.Contains("Boost"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 1.6f);
            }

            return material;
        }

        private static Color Palette(string key)
        {
            switch (key)
            {
                case "PlayerBody": return new Color(0.65f, 0.72f, 0.76f);
                case "PlayerTrim": return new Color(0.1f, 0.24f, 0.34f);
                case "PlayerEyeGlow": return new Color(0.1f, 0.85f, 1f);
                case "Platform": return new Color(0.25f, 0.32f, 0.38f);
                case "PlatformEdge": return new Color(0.1f, 0.72f, 1f);
                case "Route": return new Color(0.22f, 0.42f, 0.55f);
                case "Optional": return new Color(0.35f, 0.24f, 0.56f);
                case "Danger": return new Color(0.45f, 0.14f, 0.12f);
                case "CoreGlow": return new Color(1f, 0.45f, 0.08f);
                case "GateGlow": return new Color(0.05f, 0.9f, 0.7f);
                case "LaserGlow": return new Color(1f, 0.05f, 0.05f);
                case "StormGlow": return new Color(0.55f, 0.34f, 1f);
                case "BoostGlow": return new Color(0.1f, 0.65f, 1f);
                case "LaunchGlow": return new Color(0.25f, 1f, 0.55f);
                case "Wind": return new Color(0.65f, 0.9f, 1f);
                case "Gravity": return new Color(0.65f, 0.25f, 1f);
                case "Chip": return new Color(1f, 0.9f, 0.2f);
                case "Memory": return new Color(0.85f, 0.55f, 1f);
                case "Cloud": return new Color(0.78f, 0.82f, 0.92f);
                case "SkyIsland": return new Color(0.22f, 0.28f, 0.31f);
                default: return new Color(0.35f, 0.38f, 0.42f);
            }
        }
    }
}

using UnityEngine;

namespace GravityCourier
{
    public static class ParticleSpawner
    {
        public static void Burst(Vector3 position, Color color, int count = 18, float lifetime = 0.55f, float speed = 3f)
        {
            var go = new GameObject("Particle Burst");
            go.transform.position = position;
            var system = go.AddComponent<ParticleSystem>();
            var main = system.main;
            main.duration = 0.15f;
            main.startLifetime = lifetime;
            main.startSpeed = speed;
            main.startSize = 0.12f;
            main.startColor = color;
            main.maxParticles = count;
            main.loop = false;

            var emission = system.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.45f;

            Object.Destroy(go, lifetime + 0.5f);
        }
    }
}

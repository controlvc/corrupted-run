using UnityEngine;

namespace CorruptedRun
{
    /// <summary>Розліт квадратних пікселів через Particle System.</summary>
    public static class PixelBurst
    {
        private static ParticleSystem system;

        public static void Emit(Vector3 position, Color32 color, int count, float power)
        {
            if (system == null) system = Create();
            for (int i = 0; i < count; i++)
            {
                ParticleSystem.EmitParams p = new ParticleSystem.EmitParams();
                p.position = position;
                p.velocity = new Vector3(Random.Range(-1f, 1f), Random.Range(0.2f, 1.3f), Random.Range(-0.3f, 0.8f)) * power;
                p.startColor = color;
                p.startSize = Random.Range(0.08f, 0.17f);
                p.startLifetime = Random.Range(0.5f, 1.1f);
                system.Emit(p, 1);
            }
        }

        private static ParticleSystem Create()
        {
            GameObject go = new GameObject("PixelBurst");
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 1.6f;
            main.maxParticles = 600;
            ParticleSystem.EmissionModule emission = ps.emission;
            emission.enabled = false; // лише ручний Emit
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.enabled = false;
            ParticleSystemRenderer view = go.GetComponent<ParticleSystemRenderer>();
            view.material = Art.FlatMaterial;
            view.sortingOrder = 25;
            return ps;
        }
    }
}

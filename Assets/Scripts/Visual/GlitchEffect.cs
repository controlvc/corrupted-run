using UnityEngine;

namespace CorruptedRun
{
    /// <summary>
    /// Постобробка камери: після зіткнення кадр на мить розшаровується на кольори,
    /// а камера здригається.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class GlitchEffect : MonoBehaviour
    {
        private static float amount;
        private Material material;
        private Vector3 basePosition;

        public static void Trigger(float power)
        {
            amount = Mathf.Clamp01(Mathf.Max(amount, power));
        }

        private void Start()
        {
            amount = 0f;
            basePosition = transform.position;
            Shader shader = Resources.Load<Shader>("Shaders/Glitch");
            if (shader != null && shader.isSupported) material = new Material(shader);
        }

        private void Update()
        {
            amount = Mathf.MoveTowards(amount, 0f, Time.deltaTime * 1.6f);
            Vector3 shake = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0f) * amount * amount * 0.35f;
            transform.position = basePosition + shake;
        }

        private void OnRenderImage(RenderTexture source, RenderTexture destination)
        {
            if (material == null || amount <= 0.01f)
            {
                Graphics.Blit(source, destination);
                return;
            }
            material.SetFloat("_Amount", amount);
            material.SetFloat("_Seed", Mathf.Floor(Time.time * 24f));
            Graphics.Blit(source, destination, material);
        }
    }
}

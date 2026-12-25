using UnityEngine;

namespace CorruptedRun
{
    /// <summary>Стіна, яку пробиває лише персонаж із SizeRatio понад 0,6; менший відскакує.</summary>
    public class Firewall : Obstacle
    {
        public float minSizeToBreak = Balance.BigThreshold;

        protected override string SpriteName { get { return "firewall"; } }
        protected override int DefaultDamage { get { return 20; } }

        public override void OnHit(PlayerController p)
        {
            if (p.Body.SizeRatio > minSizeToBreak)
            {
                Break();
                return;
            }
            bool bounced = !p.Invulnerable;
            Damage(p);
            if (bounced) GameManager.Instance.Bounce();
        }

        public void Break()
        {
            used = true;
            for (int i = 0; i < 26; i++)
            {
                Vector3 p = transform.position + new Vector3(Random.Range(-1.3f, 1.3f), Random.Range(0.1f, 2.2f), 0f);
                Color32 color = i % 3 == 0 ? new Color32(255, 140, 30, 255) : new Color32(170, 45, 25, 255);
                PixelBurst.Emit(p, color, 1, 6f);
            }
            GlitchEffect.Trigger(0.15f);
            GameManager.Instance.Sound.PlaySfx("break");
            ReturnToPool();
        }
    }
}

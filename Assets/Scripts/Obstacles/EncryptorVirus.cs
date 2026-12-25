using UnityEngine;

namespace CorruptedRun
{
    /// <summary>
    /// "Шифрувальник": за 30 м до гравця 1 с попереджає блиманням,
    /// а потім на 3 с робить доріжку непрохідною.
    /// </summary>
    public class EncryptorVirus : Virus
    {
        private const float ActivationDistance = 30f;
        [SerializeField] private float warnTime = 1f;
        [SerializeField] private float lockTime = 3f;
        private bool activated;

        protected override string SpriteName { get { return "encryptor"; } }
        protected override int DefaultDamage { get { return 10; } }

        public override void OnSpawn()
        {
            base.OnSpawn();
            activated = false;
            trigger.enabled = false; // шкодить заблокована доріжка, а не сам вірус
        }

        public override void Move()
        {
            // Висить над доріжкою й погойдується.
            Vector3 p = transform.localPosition;
            p.y = 1f + Mathf.Sin(Time.time * 3f) * 0.2f;
            transform.localPosition = p;

            if (activated || transform.position.z > ActivationDistance) return;
            activated = true;
            LockLane(Lane);
        }

        public void LockLane(int lane)
        {
            GameManager.Instance.Level.LockLane(lane, warnTime, lockTime);
        }

        public override void OnHit(PlayerController p) { }
    }
}

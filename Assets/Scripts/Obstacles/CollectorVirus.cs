using UnityEngine;

namespace CorruptedRun
{
    /// <summary>"Збирач" летить над трасою й забирає уламки раніше за гравця.</summary>
    public class CollectorVirus : Virus
    {
        private const float LifeTime = 9f;
        private const float DigestTime = 0.35f; // пауза після кожного уламка, щоб гравець мав шанс
        [SerializeField] private float searchRange = 25f;
        private float life, digest;
        private PixelPickup target;

        protected override string SpriteName { get { return "collector"; } }
        protected override int DefaultDamage { get { return 0; } }

        public override void OnSpawn()
        {
            base.OnSpawn();
            life = LifeTime;
            digest = 0f;
            target = null;
            trigger.enabled = false; // гравцю не шкодить
        }

        public override void ReturnToPool()
        {
            GameManager.Instance.Level.ForgetCollector(this);
            base.ReturnToPool();
        }

        public override void Move()
        {
            float dt = Time.deltaTime;
            life -= dt;
            digest -= dt;
            moveSpeed = 1.2f * GameManager.Instance.RunSpeed;

            if (life <= 0f)
            {
                transform.position += new Vector3(0f, 6f, 10f) * dt; // відлітає
                if (transform.position.y > 9f) ReturnToPool();
                return;
            }

            if (digest > 0f) return;
            if (target == null || !target.IsAvailable() || target.transform.position.z < 0f) target = FindNearestPixel();
            Vector3 goal = target != null
                ? target.transform.position
                : new Vector3(Mathf.Sin(Time.time * 1.5f) * 3f, 2.4f, 20f);
            // Швидкість 1,2 · runSpeed відлічується відносно траси, яка сама рухається до гравця.
            if (target != null) transform.position += Vector3.back * GameManager.Instance.RunSpeed * dt;
            transform.position = Vector3.MoveTowards(transform.position, goal, moveSpeed * dt);

            if (target != null && (target.transform.position - transform.position).sqrMagnitude < 0.16f) CollectPixel(target);
        }

        /// <summary>Найближчий доступний уламок попереду гравця в межах 25 м (мінімальна відстань по Z).</summary>
        public PixelPickup FindNearestPixel()
        {
            PixelPickup best = null;
            float bestZ = searchRange;
            foreach (PixelPickup p in PixelPickup.Active)
            {
                float z = p.transform.position.z;
                if (z <= 0f || z >= bestZ || !p.IsAvailable()) continue;
                bestZ = z;
                best = p;
            }
            return best;
        }

        public void CollectPixel(PixelPickup p)
        {
            PixelBurst.Emit(p.transform.position, new Color32(255, 60, 200, 255), 4, 2.5f);
            p.ReturnToPool();
            target = null;
            digest = DigestTime;
        }

        public override void OnHit(PlayerController p) { }
    }
}

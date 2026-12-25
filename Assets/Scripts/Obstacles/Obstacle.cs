using UnityEngine;

namespace CorruptedRun
{
    /// <summary>Абстрактна перешкода з базовою шкодою D.</summary>
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider))]
    public abstract class Obstacle : MonoBehaviour, IPoolable
    {
        [Tooltip("Базова шкода D з формули втрати пікселів.")]
        [SerializeField] protected int baseDamage;

        protected SpriteRenderer view;
        protected BoxCollider trigger;
        protected bool used; // кожна перешкода спрацьовує один раз

        public ObjectPool Pool { get; set; }
        public int Lane { get; set; }
        public int BaseDamage { get { return baseDamage; } }

        protected abstract string SpriteName { get; }
        protected abstract int DefaultDamage { get; }
        protected virtual Vector3 TriggerSize { get { return new Vector3(2.6f, 2.4f, 0.9f); } }

        protected virtual void Awake()
        {
            if (baseDamage <= 0) baseDamage = DefaultDamage;
            view = GetComponent<SpriteRenderer>();
            view.sprite = Art.Get(SpriteName);
            view.sortingOrder = 10;
            trigger = GetComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = TriggerSize;
            trigger.center = new Vector3(0f, TriggerSize.y * 0.5f, 0f);
        }

        public virtual void OnSpawn()
        {
            used = false;
        }

        /// <summary>Персонаж увійшов у тригер перешкоди.</summary>
        public void Touch(PlayerController p)
        {
            if (!used) OnHit(p);
        }

        public abstract void OnHit(PlayerController p);

        public virtual void ReturnToPool()
        {
            Pool.Return(gameObject);
        }

        /// <summary>Вибиває з персонажа пікселі з того боку, звідки прийшов удар.</summary>
        protected void Damage(PlayerController p)
        {
            used = true;
            if (p.Invulnerable) return;
            float side = transform.position.x - p.transform.position.x;
            if (Mathf.Abs(side) < 0.2f) side = Random.value < 0.5f ? -1f : 1f; // лобовий удар
            p.TakeHit(baseDamage, p.transform.position + new Vector3(Mathf.Sign(side), 1f, 0f));
        }

        protected virtual void LateUpdate()
        {
            Color c = Color.white;
            c.a = Art.DistanceFade(transform.position.z) * (used ? 0.35f : 1f);
            view.color = c;
            // Ближчі об'єкти малюються поверх дальших, а ті, що вже за персонажем, - поверх нього.
            view.sortingOrder = transform.position.z < -0.5f ? 30 : 10;
        }
    }
}

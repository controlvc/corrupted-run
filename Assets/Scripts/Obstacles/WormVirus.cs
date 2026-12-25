using UnityEngine;

namespace CorruptedRun
{
    /// <summary>"Черв'як" повзе назустріч гравцю й займає доріжку повністю - його треба оминути.</summary>
    public class WormVirus : Virus
    {
        protected override string SpriteName { get { return "worm_0"; } }
        protected override int DefaultDamage { get { return 17; } }
        protected override Vector3 TriggerSize { get { return new Vector3(2.6f, 3.2f, 0.9f); } }

        public override void OnSpawn()
        {
            base.OnSpawn();
            moveSpeed = 4f;
        }

        public override void Move()
        {
            view.sprite = Art.Get(Mathf.Repeat(Time.time * 6f, 2f) < 1f ? "worm_0" : "worm_1");
            if (transform.position.z < 25f) transform.position += Vector3.back * moveSpeed * Time.deltaTime;
        }

        public override void OnHit(PlayerController p)
        {
            Damage(p);
        }
    }
}

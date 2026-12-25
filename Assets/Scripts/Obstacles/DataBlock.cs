using UnityEngine;

namespace CorruptedRun
{
    /// <summary>Блок даних: низький треба перестрибнути, високий - проїхати підкатом.</summary>
    public class DataBlock : Obstacle
    {
        protected override string SpriteName { get { return "block_low"; } }
        protected override int DefaultDamage { get { return 10; } }

        public void SetHigh(bool high)
        {
            view.sprite = Art.Get(high ? "block_high" : "block_low");
            trigger.size = high ? new Vector3(2.4f, 1.3f, 0.9f) : new Vector3(2.4f, 0.75f, 0.9f);
            trigger.center = new Vector3(0f, high ? 1.85f : 0.375f, 0f);
        }

        public override void OnHit(PlayerController p)
        {
            Damage(p);
        }
    }
}

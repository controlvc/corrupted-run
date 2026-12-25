namespace CorruptedRun
{
    /// <summary>Вузька щілина: без втрат проходить лише персонаж із SizeRatio менше 0,3.</summary>
    public class NarrowGap : Obstacle
    {
        public float maxSizeToPass = Balance.SmallThreshold;

        protected override string SpriteName { get { return "gap"; } }
        protected override int DefaultDamage { get { return 15; } }

        public override void OnHit(PlayerController p)
        {
            if (p.Body.SizeRatio < maxSizeToPass) return;
            Damage(p);
        }
    }
}

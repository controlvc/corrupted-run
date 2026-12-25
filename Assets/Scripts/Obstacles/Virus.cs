namespace CorruptedRun
{
    /// <summary>Абстрактний вірус - перешкода, що рухається сама.</summary>
    public abstract class Virus : Obstacle
    {
        protected float moveSpeed;

        public abstract void Move();

        protected virtual void Update()
        {
            if (GameManager.Instance.State == GameState.Running) Move();
        }
    }
}

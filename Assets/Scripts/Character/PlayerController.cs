using UnityEngine;

namespace CorruptedRun
{
    /// <summary>Стани анімації персонажа (граф станів на рис. 2.12 архітектурного проєкту).</summary>
    public enum PlayerAnim { Run, LaneSwitch, Jump, Slide, Hit, Crumble }

    /// <summary>
    /// Рух персонажа: доріжки, стрибок, підкат, обробка зіткнень.
    /// Персонаж лишається на Z = 0, назустріч йому рухається траса.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(BoxCollider), typeof(PixelBody))]
    public class PlayerController : MonoBehaviour
    {
        private const float JumpVelocity = 13.5f;
        private const float Gravity = 41.5f;
        private const float SlideDuration = 0.65f;
        private const float InvulnerableTime = 0.5f;
        private static readonly Vector3 FullHitbox = new Vector3(1.3f, 1.9f, 0.6f); // h0

        private int lane = 1;
        private float laneFromX, laneTime = 1f;
        private float height, verticalSpeed, slideTimer, hitTimer, animClock;
        private PixelBody body;
        private BoxCollider hitbox;
        private SpriteRenderer shadow;

        public int Lane { get { return lane; } }
        public PixelBody Body { get { return body; } }
        public bool Invulnerable { get { return hitTimer > 0f; } }
        public PlayerAnim Anim { get; private set; }

        private bool Running
        {
            get { return GameManager.Instance != null && GameManager.Instance.State == GameState.Running; }
        }

        private void Awake()
        {
            body = GetComponent<PixelBody>();

            Rigidbody rb = GetComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            hitbox = GetComponent<BoxCollider>();
            hitbox.isTrigger = true;

            GameObject shadowObject = new GameObject("Shadow");
            shadowObject.transform.SetParent(transform, false);
            shadow = shadowObject.AddComponent<SpriteRenderer>();
            shadow.sprite = Art.Get("shadow", 0.5f);
            shadow.sortingOrder = 4;
        }

        public void ResetRun()
        {
            gameObject.SetActive(true);
            lane = 1;
            laneTime = 1f;
            laneFromX = 0f;
            height = verticalSpeed = slideTimer = hitTimer = 0f;
            transform.position = Vector3.zero;
            body.SetPixelCount(Balance.BasePixels);
            body.View.enabled = true;
            shadow.enabled = true;
            Anim = PlayerAnim.Run;
        }

        public void ChangeLane(int dir)
        {
            int target = lane + dir;
            if (target < 0 || target > 2) return;
            if (GameManager.Instance.Level.IsLaneLocked(target))
            {
                GameManager.Instance.Sound.PlaySfx("denied");
                return;
            }
            MoveToLane(target);
            GameManager.Instance.Sound.PlaySfx("lane");
        }

        private void MoveToLane(int target)
        {
            laneFromX = transform.position.x;
            laneTime = 0f;
            lane = target;
        }

        public void Jump()
        {
            if (height > 0f) return;
            slideTimer = 0f;
            verticalSpeed = JumpVelocity;
            height = 0.001f;
            GameManager.Instance.Sound.PlaySfx("jump");
        }

        public void Slide()
        {
            if (height > 0f) verticalSpeed = -JumpVelocity * 1.4f; // швидке приземлення
            slideTimer = SlideDuration;
            GameManager.Instance.Sound.PlaySfx("slide");
        }

        /// <summary>Втрата пікселів від перешкоди; кількість залежить від швидкості траси.</summary>
        public void TakeHit(int baseDamage, Vector3 hit)
        {
            LosePixels(Balance.Damage(baseDamage, GameManager.Instance.RunSpeed), hit);
        }

        /// <summary>
        /// "Шифрувальник" заблокував доріжку, на якій стоїть гравець:
        /// мінус фіксована кількість пікселів і зсув на сусідню вільну доріжку.
        /// </summary>
        public void PushFromLockedLane(int damage)
        {
            int locked = lane;
            int target = locked == 1 ? (Random.value < 0.5f ? 0 : 2) : 1;
            LosePixels(damage, transform.position + new Vector3(locked - target, 1f, 0f));
            if (Running) MoveToLane(target);
        }

        private void LosePixels(int count, Vector3 hit)
        {
            if (!Running) return;
            body.RemovePixels(hit, count);
            body.SpawnDebris();
            hitTimer = InvulnerableTime;
            GlitchEffect.Trigger(0.25f + count * 0.02f);
            GameManager.Instance.Sound.PlaySfx("hit");
            OnSizeChanged(body.PixelCount, body.SizeRatio);
        }

        /// <summary>Повідомляє GameManager про новий розмір персонажа.</summary>
        public void OnSizeChanged(int count, float ratio)
        {
            UpdateHitbox();
            GameManager.Instance.OnSizeChanged(count, ratio);
            if (count > 0) return;

            Anim = PlayerAnim.Crumble;
            body.Crumble();
            body.View.enabled = false;
            shadow.enabled = false;
            GameManager.Instance.GameOver();
        }

        /// <summary>Демо-клавіші 1-3.</summary>
        public void SetPixels(int count)
        {
            body.SetPixelCount(count);
            OnSizeChanged(body.PixelCount, body.SizeRatio);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!Running) return;

            PixelPickup pickup = other.GetComponent<PixelPickup>();
            if (pickup != null)
            {
                if (!pickup.IsAvailable()) return; // уламок уже забрав "Збирач"
                for (int i = 0; i < pickup.value; i++)
                    if (!body.AddPixel()) GameManager.Instance.Score.AddBonus(Balance.BonusForExtraPixel);
                pickup.Collect();
                GameManager.Instance.Sound.PlaySfx("pickup");
                OnSizeChanged(body.PixelCount, body.SizeRatio);
                return;
            }

            Obstacle obstacle = other.GetComponent<Obstacle>();
            if (obstacle != null) obstacle.Touch(this);
        }

        private void Update()
        {
            if (!Running) return;
            float dt = Time.deltaTime;

            laneTime += dt / body.LaneSwitchTime;
            float x = Mathf.Lerp(laneFromX, Balance.LaneX(lane), Mathf.SmoothStep(0f, 1f, laneTime));

            if (height > 0f)
            {
                height += verticalSpeed * dt;
                verticalSpeed -= Gravity * dt;
                if (height <= 0f) { height = 0f; verticalSpeed = 0f; }
            }
            else if (slideTimer > 0f) slideTimer -= dt;
            if (hitTimer > 0f) hitTimer -= dt;

            transform.position = new Vector3(x, height, 0f);
            UpdateHitbox();
            Animate(dt);
        }

        private bool IsSliding { get { return slideTimer > 0f && height <= 0f; } }

        private void UpdateHitbox()
        {
            Vector3 size = FullHitbox * body.HitboxScale;
            size.z = FullHitbox.z; // глибина стала, щоб на великій швидкості не проскочити тригер
            if (IsSliding) size.y *= 0.5f;
            hitbox.size = size;
            hitbox.center = new Vector3(0f, size.y * 0.5f + 0.03f, 0f);
        }

        private void Animate(float dt)
        {
            if (hitTimer > 0f) Anim = PlayerAnim.Hit;
            else if (height > 0f) Anim = PlayerAnim.Jump;
            else if (IsSliding) Anim = PlayerAnim.Slide;
            else if (laneTime < 1f) Anim = PlayerAnim.LaneSwitch;
            else Anim = PlayerAnim.Run;

            animClock += dt * GameManager.Instance.RunSpeed * 0.9f;
            bool legsMove = height <= 0f && !IsSliding;
            body.SetWalkFrame(legsMove ? ((int)animClock % 2 == 0 ? 1 : 2) : 0);

            float s = body.VisualScale;
            Vector3 scale = new Vector3(s, s, 1f);
            if (IsSliding) scale = new Vector3(s * 1.2f, s * 0.5f, 1f);
            else if (height > 0f) scale = new Vector3(s * 0.94f, s * 1.06f, 1f);
            Transform view = body.View.transform;
            view.localScale = scale;
            view.localPosition = new Vector3(0f, legsMove ? Mathf.Abs(Mathf.Sin(animClock * Mathf.PI)) * 0.06f : 0f, 0f);

            float lean = laneTime < 1f ? Mathf.Sign(laneFromX - Balance.LaneX(lane)) * 10f * (1f - laneTime) : 0f;
            view.localRotation = Quaternion.Euler(0f, 0f, lean);
            body.View.enabled = hitTimer <= 0f || Mathf.Repeat(hitTimer * 14f, 1f) > 0.35f; // блимання після удару

            shadow.transform.position = new Vector3(transform.position.x, 0.02f, 0f);
            shadow.transform.localScale = Vector3.one * s * Mathf.Lerp(1f, 0.6f, height / 2.2f);
        }
    }
}

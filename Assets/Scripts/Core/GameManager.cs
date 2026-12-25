using System.Collections;
using UnityEngine;

namespace CorruptedRun
{
    public enum GameState { MainMenu, Running, Paused, GameOver }

    /// <summary>
    /// Головний керуючий модуль: стани гри, швидкість траси, запуск і завершення забігу,
    /// обмін даними між модулями.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private PlayerController player;
        [SerializeField] private LevelGenerator level;
        [SerializeField] private ScoreManager score;
        [SerializeField] private UIManager ui;
        [SerializeField] private AudioManager sound;

        private GameState state = GameState.MainMenu;
        private float runSpeed;
        private float bounceTimer;

        public GameState State { get { return state; } }
        public float RunSpeed { get { return runSpeed; } }
        public PlayerController Player { get { return player; } }
        public LevelGenerator Level { get { return level; } }
        public ScoreManager Score { get { return score; } }
        public UIManager UI { get { return ui; } }
        public AudioManager Sound { get { return sound; } }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Application.targetFrameRate = 60;

            player = Ensure(player, "Player");
            level = Ensure(level, "LevelGenerator");
            score = Ensure(score, "ScoreManager");
            ui = Ensure(ui, "UIManager");
            sound = Ensure(sound, "AudioManager");
            Ensure<InputController>(null, "InputController");
            Ensure<Backdrop>(null, "Backdrop");
        }

        private void Start()
        {
            GoToMainMenu();
        }

        /// <summary>Повертає модуль зі сцени або створює його, якщо у сцені його немає.</summary>
        private static T Ensure<T>(T current, string objectName) where T : MonoBehaviour
        {
            if (current != null) return current;
            T found = FindAnyObjectByType<T>();
            return found != null ? found : new GameObject(objectName).AddComponent<T>();
        }

        private void Update()
        {
            if (state != GameState.Running) return;

            float dt = Time.deltaTime;
            if (bounceTimer > 0f)
            {
                // Відскок від файрвола: світ коротко відкочується назад, дистанція не рахується.
                bounceTimer -= dt;
                level.MoveWorld(-8f * dt);
                return;
            }

            runSpeed = Mathf.Min(Balance.MaxSpeed, runSpeed + Balance.Acceleration * dt);
            float step = runSpeed * dt;
            level.MoveWorld(step);
            score.AddDistance(step);
            ui.UpdateHUD(score.Score, score.Multiplier, player.Body.PixelCount, score.Distance);
        }

        public void StartRun()
        {
            StopAllCoroutines();
            Time.timeScale = 1f;
            runSpeed = Balance.StartSpeed;
            bounceTimer = 0f;
            score.ResetRun();
            level.GenerateTrack();
            player.ResetRun();
            state = GameState.Running;
            ui.ShowHUD();
            sound.PlaySfx("click");
            OnSizeChanged(player.Body.PixelCount, player.Body.SizeRatio);
        }

        public void PauseGame()
        {
            if (state != GameState.Running) return;
            state = GameState.Paused;
            Time.timeScale = 0f;
            ui.ShowPause();
        }

        public void ResumeGame()
        {
            if (state != GameState.Paused) return;
            state = GameState.Running;
            Time.timeScale = 1f;
            ui.ShowHUD();
        }

        public void GoToMainMenu()
        {
            StopAllCoroutines();
            Time.timeScale = 1f;
            state = GameState.MainMenu;
            level.Clear();
            player.gameObject.SetActive(false);
            ui.ShowMainMenu(SaveSystem.LoadRecord());
        }

        /// <summary>PixelBody -> PlayerController -> GameManager -> ScoreManager та UIManager.</summary>
        public void OnSizeChanged(int count, float ratio)
        {
            score.UpdateMultiplier(ratio);
            ui.UpdateHUD(score.Score, score.Multiplier, count, score.Distance);
        }

        public void Bounce()
        {
            bounceTimer = 0.3f;
        }

        public void GameOver()
        {
            if (state != GameState.Running) return;
            state = GameState.GameOver;
            sound.PlaySfx("crumble");
            StartCoroutine(GameOverRoutine(score.FinishRun()));
        }

        private IEnumerator GameOverRoutine(RunStats stats)
        {
            yield return new WaitForSeconds(1.2f); // час на анімацію розсипання
            ui.ShowGameOver(stats);
        }
    }
}

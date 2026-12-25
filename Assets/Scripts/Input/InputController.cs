using UnityEngine;
#if CR_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace CorruptedRun
{
    /// <summary>
    /// Зчитує команди гравця з клавіатури й передає їх PlayerController.
    /// Якщо у проєкті встановлено пакет Input System, використовується він,
    /// інакше - вбудований Input Manager.
    /// </summary>
    public class InputController : MonoBehaviour
    {
        [Tooltip("Клавіші 1, 2, 3 миттєво роблять персонажа великим, середнім або малим (для показу).")]
        [SerializeField] private bool demoKeys = true;

        private void Update()
        {
            ReadInput();
        }

        public void ReadInput()
        {
            GameManager game = GameManager.Instance;
            if (game == null) return;

            if (Pressed(KeyCode.Escape))
            {
                if (game.State == GameState.Running) game.PauseGame();
                else if (game.State == GameState.Paused) game.ResumeGame();
                return;
            }
            if (game.State != GameState.Running) return;

            if (Pressed(KeyCode.A) || Pressed(KeyCode.LeftArrow)) OnLaneInput(-1);
            if (Pressed(KeyCode.D) || Pressed(KeyCode.RightArrow)) OnLaneInput(1);
            if (Pressed(KeyCode.W) || Pressed(KeyCode.UpArrow) || Pressed(KeyCode.Space)) game.Player.Jump();
            if (Pressed(KeyCode.S) || Pressed(KeyCode.DownArrow)) game.Player.Slide();

            if (!demoKeys) return;
            if (Pressed(KeyCode.Alpha1)) game.Player.SetPixels(150);
            if (Pressed(KeyCode.Alpha2)) game.Player.SetPixels(75);
            if (Pressed(KeyCode.Alpha3)) game.Player.SetPixels(35);
        }

        public void OnLaneInput(int dir)
        {
            GameManager.Instance.Player.ChangeLane(dir);
        }

#if CR_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
        private static bool Pressed(KeyCode key)
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return false;
            switch (key)
            {
                case KeyCode.Escape: return kb.escapeKey.wasPressedThisFrame;
                case KeyCode.A: return kb.aKey.wasPressedThisFrame;
                case KeyCode.D: return kb.dKey.wasPressedThisFrame;
                case KeyCode.W: return kb.wKey.wasPressedThisFrame;
                case KeyCode.S: return kb.sKey.wasPressedThisFrame;
                case KeyCode.LeftArrow: return kb.leftArrowKey.wasPressedThisFrame;
                case KeyCode.RightArrow: return kb.rightArrowKey.wasPressedThisFrame;
                case KeyCode.UpArrow: return kb.upArrowKey.wasPressedThisFrame;
                case KeyCode.DownArrow: return kb.downArrowKey.wasPressedThisFrame;
                case KeyCode.Space: return kb.spaceKey.wasPressedThisFrame;
                case KeyCode.Alpha1: return kb.digit1Key.wasPressedThisFrame;
                case KeyCode.Alpha2: return kb.digit2Key.wasPressedThisFrame;
                case KeyCode.Alpha3: return kb.digit3Key.wasPressedThisFrame;
                default: return false;
            }
        }
#else
        private static bool Pressed(KeyCode key)
        {
            return Input.GetKeyDown(key);
        }
#endif
    }
}

using UnityEngine;

namespace CorruptedRun
{
    /// <summary>Обробляє натискання кнопок головного меню.</summary>
    public class MainMenu : MonoBehaviour
    {
        public void PlayGame()
        {
            GameManager.Instance.StartRun();
        }

        public void ShowControls()
        {
            GameManager.Instance.UI.ShowControls(true);
        }

        public void ShowRecords()
        {
            GameManager.Instance.UI.ShowRecords(true);
        }

        public void ToggleSound()
        {
            AudioManager sound = GameManager.Instance.Sound;
            sound.SetMuted(!sound.Muted);
            GameManager.Instance.UI.RefreshSound();
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}

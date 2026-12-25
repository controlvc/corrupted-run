using UnityEngine;

namespace CorruptedRun
{
    /// <summary>
    /// Якщо гру запущено з порожньої сцени (не Main.unity), створює GameManager,
    /// а він - решту модулів. Завдяки цьому Play працює з будь-якої сцени проєкту.
    /// </summary>
    public static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureGame()
        {
            if (GameManager.Instance == null)
                new GameObject("GameManager").AddComponent<GameManager>();
        }
    }
}

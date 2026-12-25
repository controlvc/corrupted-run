using UnityEngine;

namespace CorruptedRun
{
    /// <summary>Логотип з глітч-ефектом: кольорові копії тексту час від часу зміщуються.</summary>
    public class LogoGlitch : MonoBehaviour
    {
        private RectTransform cyan, magenta;
        private Vector2 home;

        public void Init(RectTransform cyanCopy, RectTransform magentaCopy)
        {
            cyan = cyanCopy;
            magenta = magentaCopy;
            home = cyan.anchoredPosition;
        }

        private void Update()
        {
            if (cyan == null) return;
            bool burst = Mathf.Repeat(Time.unscaledTime, 2.4f) < 0.25f;
            float k = burst ? Random.Range(4f, 11f) : 3f;
            float y = burst ? Random.Range(-3f, 3f) : 0f;
            cyan.anchoredPosition = home + new Vector2(-k, y);
            magenta.anchoredPosition = home + new Vector2(k, -y);
        }
    }
}

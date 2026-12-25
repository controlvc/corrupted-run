using UnityEngine;

namespace CorruptedRun
{
    /// <summary>Камера за спиною персонажа, силуети мікросхем і фрагменти коду в повітрі.</summary>
    public class Backdrop : MonoBehaviour
    {
        private const int CodeCount = 18;
        private static SpriteRenderer city;
        private static Color targetTint = Color.white;
        private readonly Transform[] code = new Transform[CodeCount];

        public static void SetTint(Color color)
        {
            targetTint = color;
        }

        private void Awake()
        {
            SetupCamera();

            // Смуга неба ховає трасу за межею видимості; колір зони на неї не впливає.
            GameObject sky = new GameObject("Sky");
            sky.transform.SetParent(transform, false);
            sky.transform.position = new Vector3(0f, 10f, Balance.ViewDistance);
            sky.transform.localScale = new Vector3(160f, 20f, 1f);
            SpriteRenderer skyView = sky.AddComponent<SpriteRenderer>();
            skyView.sprite = Art.WhiteSquare;
            skyView.color = new Color32(10, 14, 32, 255);
            skyView.sortingOrder = 1;

            GameObject go = new GameObject("City");
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(0f, 0f, Balance.ViewDistance);
            go.transform.localScale = Vector3.one * 2.2f;
            city = go.AddComponent<SpriteRenderer>();
            city.sprite = Art.Get("city");
            city.sortingOrder = 2;
            targetTint = Color.white;

            for (int i = 0; i < CodeCount; i++)
            {
                GameObject word = new GameObject("Code " + i);
                word.transform.SetParent(transform, false);
                SpriteRenderer view = word.AddComponent<SpriteRenderer>();
                view.sprite = Art.Get("code_" + i % 7, 0.5f);
                view.color = new Color(1f, 1f, 1f, 0.55f);
                view.sortingOrder = 5;
                code[i] = word.transform;
                Scatter(i, Random.Range(2f, Balance.ViewDistance));
            }
        }

        private static void SetupCamera()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject go = new GameObject("Main Camera");
                go.tag = "MainCamera";
                cam = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }
            cam.transform.position = new Vector3(0f, 5f, -6f);
            cam.transform.rotation = Quaternion.Euler(12.5f, 0f, 0f);
            cam.orthographic = false;
            cam.fieldOfView = 60f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 300f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(10, 14, 32, 255);
            cam.transparencySortMode = TransparencySortMode.Orthographic;
            if (cam.GetComponent<GlitchEffect>() == null) cam.gameObject.AddComponent<GlitchEffect>();
        }

        private void Scatter(int i, float z)
        {
            float side = Random.value < 0.5f ? -1f : 1f;
            code[i].position = new Vector3(side * Random.Range(7f, 24f), Random.Range(1f, 8f), z);
        }

        private void Update()
        {
            GameManager game = GameManager.Instance;
            city.color = Color.Lerp(city.color, targetTint, Time.deltaTime * 2f);
            float speed = game != null && game.State == GameState.Running ? game.RunSpeed : 0f;
            for (int i = 0; i < CodeCount; i++)
            {
                code[i].position += Vector3.back * speed * 0.8f * Time.deltaTime;
                if (code[i].position.z < 1f) Scatter(i, Balance.ViewDistance);
            }
        }
    }
}

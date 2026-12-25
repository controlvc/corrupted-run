using System.Collections.Generic;
using UnityEngine;

namespace CorruptedRun
{
    /// <summary>Завантаження спрайтів і шрифтів з Resources (32 пікселі текстури = 1 м).</summary>
    public static class Art
    {
        private const float PixelsPerMeter = 32f;
        private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();
        private static Material flat;
        private static Sprite white;

        /// <summary>pivotY = 0 - опора знизу (об'єкт стоїть на трасі), 0.5 - по центру.</summary>
        public static Sprite Get(string spriteName, float pivotY = 0f, float pixelsPerUnit = PixelsPerMeter)
        {
            string key = spriteName + "/" + pivotY + "/" + pixelsPerUnit;
            Sprite sprite;
            if (cache.TryGetValue(key, out sprite) && sprite != null) return sprite;

            Texture2D tex = Resources.Load<Texture2D>("Sprites/" + spriteName);
            if (tex == null)
            {
                Debug.LogWarning("Не знайдено спрайт " + spriteName);
                return WhiteSquare;
            }
            tex.filterMode = FilterMode.Point;
            sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, pivotY),
                                   pixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.name = spriteName;
            cache[key] = sprite;
            return sprite;
        }

        /// <summary>Спрайт для інтерфейсу: 1 піксель текстури = 1 одиниця Canvas.</summary>
        public static Sprite UI(string spriteName)
        {
            return Get(spriteName, 0.5f, 100f);
        }

        public static Font LoadFont(string fontName)
        {
            return Resources.Load<Font>("Fonts/" + fontName);
        }

        /// <summary>Матеріал без освітлення, що бере колір з вершин.</summary>
        public static Material FlatMaterial
        {
            get
            {
                if (flat == null) flat = new Material(Shader.Find("Sprites/Default"));
                return flat;
            }
        }

        /// <summary>Білий квадрат 1 x 1 м.</summary>
        public static Sprite WhiteSquare
        {
            get
            {
                if (white == null)
                {
                    Texture2D tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                    Color32[] data = new Color32[16];
                    for (int i = 0; i < 16; i++) data[i] = new Color32(255, 255, 255, 255);
                    tex.SetPixels32(data);
                    tex.Apply();
                    white = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
                    white.name = "white";
                }
                return white;
            }
        }

        /// <summary>Об'єкти плавно з'являються на межі видимості.</summary>
        public static float DistanceFade(float z)
        {
            return Mathf.InverseLerp(Balance.ViewDistance, Balance.ViewDistance - 6f, z);
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace CorruptedRun
{
    /// <summary>
    /// Головна механіка гри: персонаж - це масив пікселів, які одночасно є
    /// його здоров'ям і розміром. Зображення перемальовується після кожної зміни масиву.
    /// </summary>
    public class PixelBody : MonoBehaviour
    {
        public const int GridSize = 16;
        public const int BasePixels = Balance.BasePixels;

        // Рівно 150 пікселів: 1 - контур, 2 - голова, 3 - очі, 4 - тулуб (рис. 2 ескізного проєкту).
        private static readonly string[] Shape =
        {
            "0000111111000000",
            "0001222222210000",
            "0012222222222100",
            "0012211221122100",
            "0012213221322100",
            "0012222222222100",
            "0012221111222100",
            "0001222222221000",
            "0000111111110000",
            "0001444444441000",
            "0014444444444100",
            "0014414444144100",
            "0014414444144100",
            "0000101441000000",
            "0000001001000000",
            "0000011001100000"
        };

        private static readonly Color32[] Palette =
        {
            new Color32(0, 0, 0, 0),
            new Color32(38, 66, 112, 255),
            new Color32(0, 230, 255, 255),
            new Color32(255, 255, 255, 255),
            new Color32(0, 150, 220, 255)
        };

        private readonly bool[,] pixels = new bool[GridSize, GridSize]; // [рядок, стовпець]
        private readonly List<Vector2Int> lastRemoved = new List<Vector2Int>();
        private Texture2D texture;
        private SpriteRenderer view;
        private int walkFrame;

        public int PixelCount { get; private set; }
        public float SizeRatio { get; private set; }
        public float HitboxScale { get; private set; }
        public float LaneSwitchTime { get; private set; }
        public float VisualScale { get; private set; }
        public SpriteRenderer View { get { return view; } }

        private void Awake()
        {
            texture = new Texture2D(GridSize, GridSize, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;

            GameObject child = new GameObject("View");
            child.transform.SetParent(transform, false);
            view = child.AddComponent<SpriteRenderer>();
            view.sprite = Sprite.Create(texture, new Rect(0, 0, GridSize, GridSize), new Vector2(0.5f, 0f), 8f);
            view.sortingOrder = 20;
            SetPixelCount(BasePixels);
        }

        /// <summary>Вибиває до n пікселів, найближчих до точки удару. Повертає скільки вибито.</summary>
        public int RemovePixels(Vector3 hit, int n)
        {
            n = Mathf.Min(n, PixelCount);
            lastRemoved.Clear();

            // Точка удару в координатах сітки (стовпець, рядок).
            Vector3 local = hit - transform.position;
            float hx = 7.5f + Mathf.Clamp(local.x, -1f, 1f) * 8f;
            float hy = 15f - Mathf.Clamp(local.y, 0f, 2f) * 7.5f;

            List<KeyValuePair<float, Vector2Int>> alive = new List<KeyValuePair<float, Vector2Int>>();
            for (int r = 0; r < GridSize; r++)
                for (int c = 0; c < GridSize; c++)
                    if (pixels[r, c])
                    {
                        // Випадкова добавка робить край "розсипаним", а не рівним.
                        float d = Mathf.Abs(c - hx) + 0.35f * Mathf.Abs(r - hy) + Random.Range(0f, 5f);
                        alive.Add(new KeyValuePair<float, Vector2Int>(d, new Vector2Int(c, r)));
                    }
            alive.Sort((a, b) => a.Key.CompareTo(b.Key));

            for (int i = 0; i < n; i++)
            {
                Vector2Int cell = alive[i].Value;
                pixels[cell.y, cell.x] = false;
                lastRemoved.Add(cell);
            }
            RecalculateSize();
            return n;
        }

        /// <summary>Повертає один піксель на місце. false - персонаж уже повний.</summary>
        public bool AddPixel()
        {
            if (PixelCount >= BasePixels) return false;

            float best = float.MaxValue;
            Vector2Int cell = Vector2Int.zero;
            Vector2 center = AliveCenter();
            for (int r = 0; r < GridSize; r++)
                for (int c = 0; c < GridSize; c++)
                {
                    if (Shape[r][c] == '0' || pixels[r, c]) continue;
                    float d = (new Vector2(c, r) - center).sqrMagnitude;
                    if (d < best) { best = d; cell = new Vector2Int(c, r); }
                }
            pixels[cell.y, cell.x] = true;
            RecalculateSize();
            return true;
        }

        /// <summary>Перераховує SizeRatio, хітбокс і час перемикання доріжок за формулами 2.2.</summary>
        public void RecalculateSize()
        {
            int count = 0;
            foreach (bool alive in pixels) if (alive) count++;
            PixelCount = count;
            SizeRatio = (float)count / BasePixels;
            HitboxScale = Balance.HitboxScale(SizeRatio);
            LaneSwitchTime = Balance.LaneSwitchTime(SizeRatio);
            VisualScale = 0.5f + 0.5f * SizeRatio; // пропорції трьох станів з рис. 2
            Redraw();
        }

        /// <summary>
        /// Вибиті пікселі розлітаються частинками й лягають на трасу як уламки,
        /// які можна підібрати назад.
        /// </summary>
        public void SpawnDebris()
        {
            LevelGenerator level = GameManager.Instance.Level;
            foreach (Vector2Int cell in lastRemoved)
            {
                Vector3 from = CellToWorld(cell);
                PixelBurst.Emit(from, ColorOf(cell), 1, 4f);
                if (PixelCount > 0) level.SpawnDebris(from);
            }
        }

        /// <summary>Розсипання персонажа наприкінці забігу.</summary>
        public void Crumble()
        {
            for (int r = 0; r < GridSize; r++)
                for (int c = 0; c < GridSize; c++)
                    if (Shape[r][c] != '0' && (r + c) % 2 == 0)
                    {
                        Vector2Int cell = new Vector2Int(c, r);
                        PixelBurst.Emit(CellToWorld(cell), ColorOf(cell), 1, 5f);
                    }
        }

        /// <summary>Відновлює повну форму й за потреби вибиває зайве (старт забігу, демо-клавіші).</summary>
        public void SetPixelCount(int target)
        {
            for (int r = 0; r < GridSize; r++)
                for (int c = 0; c < GridSize; c++)
                    pixels[r, c] = Shape[r][c] != '0';
            RecalculateSize();
            if (target < PixelCount)
                RemovePixels(transform.position + new Vector3(-1f, 1f, 0f), PixelCount - target);
        }

        /// <summary>Кадр бігу: 0 - обидві ноги на трасі, 1 і 2 - піднято ліву або праву.</summary>
        public void SetWalkFrame(int frame)
        {
            if (frame == walkFrame) return;
            walkFrame = frame;
            Redraw();
        }

        private void Redraw()
        {
            Color32[] data = new Color32[GridSize * GridSize];
            for (int r = 0; r < GridSize; r++)
                for (int c = 0; c < GridSize; c++)
                {
                    if (!pixels[r, c]) continue;
                    int row = r;
                    bool lifted = (walkFrame == 1 && c < 8) || (walkFrame == 2 && c >= 8);
                    if (lifted && r >= 14) row = r - 1; // підтягуємо ступню на піксель угору
                    data[(GridSize - 1 - row) * GridSize + c] = Palette[Shape[r][c] - '0'];
                }
            texture.SetPixels32(data);
            texture.Apply();
        }

        private Vector2 AliveCenter()
        {
            Vector2 sum = Vector2.zero;
            int n = 0;
            for (int r = 0; r < GridSize; r++)
                for (int c = 0; c < GridSize; c++)
                    if (pixels[r, c]) { sum += new Vector2(c, r); n++; }
            return n == 0 ? new Vector2(7.5f, 7.5f) : sum / n;
        }

        private Vector3 CellToWorld(Vector2Int cell)
        {
            float s = VisualScale / 8f;
            return transform.position + new Vector3((cell.x - 7.5f) * s, (15.5f - cell.y) * s, 0f);
        }

        private static Color32 ColorOf(Vector2Int cell)
        {
            return Palette[Shape[cell.y][cell.x] - '0'];
        }
    }
}

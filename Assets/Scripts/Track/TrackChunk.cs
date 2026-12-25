using System.Collections.Generic;
using UnityEngine;

namespace CorruptedRun
{
    /// <summary>Фрагмент траси (шина даних з трьох доріжок) з точками для об'єктів.</summary>
    public class TrackChunk : MonoBehaviour, IPoolable
    {
        public float length = 36f;
        [Tooltip("Точки розміщення: два ряди по три доріжки. Якщо порожньо, створюються автоматично.")]
        public Transform[] spawnPoints;

        private Mesh mesh;
        private Zone zone;

        public ObjectPool Pool { get; set; }

        private void Awake()
        {
            if (spawnPoints == null || spawnPoints.Length == 0) CreateSpawnPoints();
            mesh = new Mesh();
            mesh.name = "Track";
            gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer view = gameObject.AddComponent<MeshRenderer>();
            view.sharedMaterial = Art.FlatMaterial;
            view.sortingOrder = 0;
        }

        private void CreateSpawnPoints()
        {
            spawnPoints = new Transform[6];
            for (int i = 0; i < 6; i++)
            {
                GameObject point = new GameObject("SpawnPoint " + (i / 3 + 1) + "." + (i % 3 + 1));
                point.transform.SetParent(transform, false);
                point.transform.localPosition = new Vector3(Balance.LaneX(i % 3), 0f, length * (i < 3 ? 0.25f : 0.75f));
                spawnPoints[i] = point.transform;
            }
        }

        public void OnSpawn() { }

        public void ReturnToPool()
        {
            // Спочатку в пул повертаються об'єкти фрагмента, потім він сам.
            foreach (IPoolable item in GetComponentsInChildren<IPoolable>())
                if (!ReferenceEquals(item, this)) item.ReturnToPool();
            Pool.Return(gameObject);
        }

        public void SetZone(Zone z)
        {
            zone = z;
            BuildMesh();
        }

        // ---------- Розміщення об'єктів ----------

        /// <summary>Заповнює фрагмент перешкодами, вірусами та уламками залежно від складності 0..1.</summary>
        public void Populate(float difficulty)
        {
            LevelGenerator level = GameManager.Instance.Level;

            if (level.TryTakeEncryptorChunk())
            {
                Spawn<EncryptorVirus>(Random.Range(0, 3), length * 0.5f);
                PixelTrail(Random.Range(0, 3), length * 0.55f, 5);
                return;
            }

            for (int row = 0; row < 2; row++)
            {
                float z = spawnPoints[row * 3].localPosition.z;
                if (level.LightRows > 0) { level.LightRows--; LightRow(z); }
                else ObstacleRow(z, difficulty);
            }

            // Стежка уламків між рядами; іноді за нею полює "Збирач".
            if (Random.value < 0.75f)
            {
                PixelTrail(Random.Range(0, 3), length * 0.36f, Random.Range(4, 8));
                if (Random.value < 0.22f + 0.2f * difficulty) level.SpawnCollector(transform.position.z + length * 0.5f);
            }
        }

        /// <summary>
        /// Ряд перешкод. Хоча б одна доріжка завжди прохідна за будь-якого розміру:
        /// вільна або з блоком даних, який можна перестрибнути чи проїхати підкатом.
        /// </summary>
        private void ObstacleRow(float z, float difficulty)
        {
            int safeLane = Random.Range(0, 3);
            float fill = Mathf.Lerp(0.6f, 0.95f, difficulty);
            for (int lane = 0; lane < 3; lane++)
            {
                if (lane == safeLane)
                {
                    if (Random.value < Mathf.Lerp(0.15f, 0.65f, difficulty)) SpawnBlock(lane, z);
                    continue;
                }
                if (Random.value > fill) continue;

                float roll = Random.value * (zone.Firewall + zone.Gap + zone.Worm + zone.Block);
                if ((roll -= zone.Firewall) < 0f) Spawn<Firewall>(lane, z);
                else if ((roll -= zone.Gap) < 0f) Spawn<NarrowGap>(lane, z);
                else if ((roll -= zone.Worm) < 0f) Spawn<WormVirus>(lane, z);
                else SpawnBlock(lane, z);
            }
        }

        /// <summary>Поки діє "Шифрувальник", трапляються лише прохідні блоки даних.</summary>
        private void LightRow(float z)
        {
            for (int lane = 0; lane < 3; lane++)
                if (Random.value < 0.4f) SpawnBlock(lane, z);
        }

        private void SpawnBlock(int lane, float z)
        {
            Spawn<DataBlock>(lane, z).SetHigh(Random.value < 0.45f);
        }

        private T Spawn<T>(int lane, float z) where T : Obstacle
        {
            T item = GameManager.Instance.Level.Take<T>();
            item.transform.SetParent(transform, false);
            item.transform.localPosition = new Vector3(Balance.LaneX(lane), 0f, z);
            item.Lane = lane;
            return item;
        }

        private void PixelTrail(int lane, float z, int count)
        {
            for (int i = 0; i < count; i++)
                GameManager.Instance.Level.Take<PixelPickup>()
                    .Place(transform, new Vector3(Balance.LaneX(lane), 0f, z + i * 1.5f));
        }

        // ---------- Вигляд ----------

        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<Color> colors = new List<Color>();
        private readonly List<int> triangles = new List<int>();

        private void BuildMesh()
        {
            vertices.Clear(); colors.Clear(); triangles.Clear();
            float half = Balance.LaneWidth * 1.5f;

            Quad(-70f, 70f, 0f, length, new Color32(13, 22, 40, 255));              // плата
            for (float z = 0f; z < length; z += 4f)                                  // доріжки на платі
                Quad(-70f, 70f, z, z + 0.06f, new Color32(30, 50, 88, 255));
            Quad(-half, half, 0f, length, zone.Surface);                            // шина даних
            for (int lane = 0; lane < 3; lane++)
                for (float z = 2f; z < length; z += 4f)
                    Quad(Balance.LaneX(lane) - 0.05f, Balance.LaneX(lane) + 0.05f, z, z + 0.35f, new Color32(45, 95, 145, 255));

            Color divider = Color.Lerp(zone.Surface, zone.Edge, 0.5f);
            Quad(-Balance.LaneWidth * 0.5f - 0.025f, -Balance.LaneWidth * 0.5f + 0.025f, 0f, length, divider);
            Quad(Balance.LaneWidth * 0.5f - 0.025f, Balance.LaneWidth * 0.5f + 0.025f, 0f, length, divider);
            Color glow = zone.Edge; glow.a = 0.22f;
            Quad(-half - 0.2f, -half + 0.2f, 0f, length, glow);
            Quad(half - 0.2f, half + 0.2f, 0f, length, glow);
            Quad(-half - 0.05f, -half + 0.05f, 0f, length, zone.Edge);
            Quad(half - 0.05f, half + 0.05f, 0f, length, zone.Edge);

            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
        }

        private void Quad(float x0, float x1, float z0, float z1, Color color)
        {
            int i = vertices.Count;
            vertices.Add(new Vector3(x0, 0f, z0));
            vertices.Add(new Vector3(x0, 0f, z1));
            vertices.Add(new Vector3(x1, 0f, z1));
            vertices.Add(new Vector3(x1, 0f, z0));
            for (int k = 0; k < 4; k++) colors.Add(color);
            triangles.Add(i); triangles.Add(i + 1); triangles.Add(i + 2);
            triangles.Add(i); triangles.Add(i + 2); triangles.Add(i + 3);
        }
    }
}

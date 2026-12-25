using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace CorruptedRun
{
    /// <summary>
    /// Генерує нескінченну трасу з фрагментів, рухає її назустріч персонажу
    /// й повертає пройдені фрагменти в пул.
    /// </summary>
    public class LevelGenerator : MonoBehaviour
    {
        private const int VisibleChunks = 4;
        private const float WarmUpDistance = 30f; // спокійний початок забігу

        private readonly List<TrackChunk> chunks = new List<TrackChunk>();
        private readonly List<CollectorVirus> collectors = new List<CollectorVirus>();
        private readonly Dictionary<Type, ObjectPool> pools = new Dictionary<Type, ObjectPool>();
        private readonly float[] warnTimers = new float[3];
        private readonly float[] lockTimers = new float[3];
        private readonly SpriteRenderer[] laneOverlays = new SpriteRenderer[3];

        private float difficulty;
        private float travelled;       // пройдено від початку забігу, м
        private float generated;       // згенеровано траси, м
        private int chunksToEncryptor;
        private int zoneIndex = -1;

        public float Difficulty { get { return difficulty; } }
        public int LightRows { get; set; }

        private void Awake()
        {
            for (int i = 0; i < 3; i++)
            {
                GameObject go = new GameObject("LaneOverlay " + (i + 1));
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(Balance.LaneX(i), 0.01f, 5f);
                go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                go.transform.localScale = new Vector3(Balance.LaneWidth, 30f, 1f);
                laneOverlays[i] = go.AddComponent<SpriteRenderer>();
                laneOverlays[i].sprite = Art.WhiteSquare;
                laneOverlays[i].sortingOrder = 3;
                laneOverlays[i].enabled = false;
            }
        }

        // ---------- Пули ----------

        public T Take<T>() where T : Component
        {
            ObjectPool pool;
            if (!pools.TryGetValue(typeof(T), out pool))
            {
                GameObject go = new GameObject("Pool " + typeof(T).Name);
                go.transform.SetParent(transform, false);
                pool = go.AddComponent<ObjectPool>();
                pool.Init(typeof(T));
                pools[typeof(T)] = pool;
            }
            return pool.Get().GetComponent<T>();
        }

        // ---------- Траса ----------

        public void GenerateTrack()
        {
            Clear();
            chunksToEncryptor = 4;
            for (int i = 0; i < VisibleChunks; i++) SpawnChunk();
            // Один порожній фрагмент позаду, щоб край траси не було видно біля камери.
            TrackChunk back = Take<TrackChunk>();
            back.transform.SetParent(transform, false);
            back.transform.position = new Vector3(0f, 0f, -back.length);
            back.SetZone(Zone.All[0]);
            chunks.Insert(0, back);
        }

        public void SpawnChunk()
        {
            float z = chunks.Count == 0 ? 0f : chunks[chunks.Count - 1].transform.position.z + chunks[chunks.Count - 1].length;
            TrackChunk chunk = Take<TrackChunk>();
            chunk.transform.SetParent(transform, false);
            chunk.transform.position = new Vector3(0f, 0f, z);
            chunk.SetZone(Zone.All[Zone.IndexAt(generated)]);
            chunks.Add(chunk);
            if (generated >= WarmUpDistance) chunk.Populate(difficulty);
            generated += chunk.length;
        }

        public void RecycleChunk(TrackChunk chunk)
        {
            chunks.Remove(chunk);
            chunk.ReturnToPool();
        }

        /// <summary>Зсуває трасу з усіма об'єктами на step метрів у напрямку -Z.</summary>
        public void MoveWorld(float step)
        {
            foreach (TrackChunk chunk in chunks) chunk.transform.position += Vector3.back * step;
            travelled += step;
            difficulty = Mathf.Clamp01(travelled / 1500f);

            while (chunks.Count > 0 && chunks[0].transform.position.z + chunks[0].length < Balance.DespawnZ)
            {
                RecycleChunk(chunks[0]);
                SpawnChunk();
            }

            int zone = Zone.IndexAt(travelled);
            if (zone != zoneIndex)
            {
                zoneIndex = zone;
                GameManager.Instance.UI.ShowZone(Zone.All[zone].Name, Zone.All[zone].Edge);
                Backdrop.SetTint(Zone.All[zone].City);
            }
        }

        public void Clear()
        {
            StopAllCoroutines(); // незавершене блокування доріжки з попереднього забігу
            for (int i = chunks.Count - 1; i >= 0; i--) RecycleChunk(chunks[i]);
            for (int i = collectors.Count - 1; i >= 0; i--) collectors[i].ReturnToPool();
            for (int i = 0; i < 3; i++) { warnTimers[i] = lockTimers[i] = 0f; laneOverlays[i].enabled = false; }
            travelled = generated = difficulty = 0f;
            LightRows = 0;
            zoneIndex = -1;
        }

        // ---------- Уламки та "Збирач" ----------

        /// <summary>Уламок, вибитий з персонажа, лягає на трасу попереду нього.</summary>
        public void SpawnDebris(Vector3 from)
        {
            Vector3 to = new Vector3(Balance.LaneX(Random.Range(0, 3)) + Random.Range(-0.9f, 0.9f), 0f, Random.Range(12f, 30f));
            foreach (TrackChunk chunk in chunks)
            {
                float z = chunk.transform.position.z;
                if (to.z < z || to.z >= z + chunk.length) continue;
                Take<PixelPickup>().Throw(chunk.transform, from, to);
                return;
            }
        }

        public void SpawnCollector(float z)
        {
            if (collectors.Count > 0) return; // одночасно полює лише один
            CollectorVirus virus = Take<CollectorVirus>();
            virus.transform.SetParent(transform, false);
            virus.transform.position = new Vector3(0f, 2.4f, z);
            collectors.Add(virus);
        }

        public void ForgetCollector(CollectorVirus virus)
        {
            collectors.Remove(virus);
        }

        // ---------- "Шифрувальник" ----------

        /// <summary>true, якщо цей фрагмент має отримати "Шифрувальника".</summary>
        public bool TryTakeEncryptorChunk()
        {
            if (--chunksToEncryptor > 0) return false;
            chunksToEncryptor = Random.Range(6, 10);
            LightRows = 5; // поки доріжку заблоковано, інші мають бути прохідними
            return true;
        }

        public bool IsLaneLocked(int lane)
        {
            return lockTimers[lane] > 0f;
        }

        public void LockLane(int lane, float warnTime, float lockTime)
        {
            warnTimers[lane] = warnTime;
            StartCoroutine(LockRoutine(lane, lockTime));
        }

        private System.Collections.IEnumerator LockRoutine(int lane, float lockTime)
        {
            while (warnTimers[lane] > 0f) yield return null;
            if (GameManager.Instance.State != GameState.Running) yield break;
            lockTimers[lane] = lockTime;
            GameManager.Instance.Sound.PlaySfx("lock");
            if (GameManager.Instance.Player.Lane == lane) GameManager.Instance.Player.PushFromLockedLane(10);
        }

        private void Update()
        {
            for (int i = 0; i < 3; i++)
            {
                bool warning = warnTimers[i] > 0f;
                bool locked = lockTimers[i] > 0f;
                laneOverlays[i].enabled = warning || locked;
                if (warning)
                {
                    warnTimers[i] -= Time.deltaTime;
                    laneOverlays[i].color = new Color(1f, 0.15f, 0.25f, Mathf.Repeat(warnTimers[i] * 5f, 1f) > 0.5f ? 0.3f : 0.08f);
                }
                else if (locked)
                {
                    lockTimers[i] -= Time.deltaTime;
                    laneOverlays[i].color = new Color(1f, 0.15f, 0.25f, 0.4f);
                }
            }
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace CorruptedRun
{
    /// <summary>Піксель-уламок: повертає персонажу 1 піксель.</summary>
    [RequireComponent(typeof(SpriteRenderer), typeof(SphereCollider))]
    public class PixelPickup : MonoBehaviour, IPoolable
    {
        /// <summary>Усі уламки на трасі - серед них "Збирач" шукає найближчий.</summary>
        public static readonly List<PixelPickup> Active = new List<PixelPickup>();

        private const float FlyTime = 0.45f;
        private const float RestHeight = 0.55f;

        public int value = 1;

        private SpriteRenderer view;
        private bool available;
        private float flyTimer, phase;
        private Vector3 flyFrom, flyTo; // локальні координати фрагмента

        public ObjectPool Pool { get; set; }

        private void Awake()
        {
            view = GetComponent<SpriteRenderer>();
            view.sprite = Art.Get("pixel", 0.5f);
            view.sortingOrder = 10;
            SphereCollider trigger = GetComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 0.7f; // збільшений радіус для зручного підбирання на бігу
        }

        private void OnDisable()
        {
            Active.Remove(this);
        }

        public void OnSpawn()
        {
            available = true;
            flyTimer = 0f;
            phase = Random.Range(0f, 6f);
            Active.Add(this);
        }

        /// <summary>Лежить на трасі від початку.</summary>
        public void Place(Transform chunk, Vector3 local)
        {
            transform.SetParent(chunk, false);
            transform.localPosition = new Vector3(local.x, RestHeight, local.z);
            Fade();
        }

        /// <summary>Вибитий з персонажа: летить дугою й лягає на трасу.</summary>
        public void Throw(Transform chunk, Vector3 worldFrom, Vector3 worldTo)
        {
            transform.SetParent(chunk, false);
            flyFrom = worldFrom - chunk.position;
            flyTo = worldTo - chunk.position;
            flyTo.y = RestHeight;
            flyTimer = FlyTime;
            transform.localPosition = flyFrom;
            available = false; // поки летить, підібрати не можна
        }

        public bool IsAvailable()
        {
            return available;
        }

        public void Collect()
        {
            available = false;
            PixelBurst.Emit(transform.position, new Color32(0, 230, 255, 255), 3, 2.5f);
            ReturnToPool();
        }

        public void ReturnToPool()
        {
            Pool.Return(gameObject);
        }

        private void Update()
        {
            if (flyTimer > 0f)
            {
                flyTimer -= Time.deltaTime;
                float t = 1f - Mathf.Clamp01(flyTimer / FlyTime);
                Vector3 p = Vector3.Lerp(flyFrom, flyTo, t);
                p.y += Mathf.Sin(t * Mathf.PI) * 1.6f;
                transform.localPosition = p;
                if (flyTimer <= 0f) available = true;
            }
            else
            {
                Vector3 p = transform.localPosition;
                p.y = RestHeight + Mathf.Sin(Time.time * 4f + phase) * 0.08f;
                transform.localPosition = p;
            }
            Fade();
        }

        private void Fade()
        {
            view.color = new Color(1f, 1f, 1f, Art.DistanceFade(transform.position.z));
        }
    }
}

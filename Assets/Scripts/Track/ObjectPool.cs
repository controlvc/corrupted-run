using System;
using System.Collections.Generic;
using UnityEngine;

namespace CorruptedRun
{
    /// <summary>Об'єкт, який після використання повертається в пул, а не знищується.</summary>
    public interface IPoolable
    {
        ObjectPool Pool { get; set; }
        void OnSpawn();
        void ReturnToPool();
    }

    /// <summary>Пул об'єктів одного типу: фрагментів траси, перешкод, вірусів або уламків.</summary>
    public class ObjectPool : MonoBehaviour
    {
        private readonly Queue<GameObject> pool = new Queue<GameObject>();
        private GameObject prefab;
        private Type componentType;

        public void Init(Type type)
        {
            componentType = type;
            prefab = Resources.Load<GameObject>("Prefabs/" + type.Name);
        }

        public GameObject Get()
        {
            GameObject go = pool.Count > 0 ? pool.Dequeue() : Create();
            go.SetActive(true);
            go.GetComponent<IPoolable>().OnSpawn();
            return go;
        }

        public void Return(GameObject go)
        {
            if (!go.activeSelf) return; // уже в пулі
            go.SetActive(false);
            go.transform.SetParent(transform, false);
            pool.Enqueue(go);
        }

        private GameObject Create()
        {
            GameObject go;
            if (prefab != null)
            {
                go = Instantiate(prefab);
                go.name = componentType.Name;
            }
            else
            {
                go = new GameObject(componentType.Name);
                go.AddComponent(componentType);
            }
            go.GetComponent<IPoolable>().Pool = this;
            return go;
        }
    }
}

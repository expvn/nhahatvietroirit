using System;
using System.Collections.Generic;
using UnityEngine;

namespace RoiRit.Core
{
    /// <summary>
    /// High-performance generic Object Pool for Unity GameObjects and Components.
    /// Eliminates garbage collection pressure and instantiation hitches.
    /// </summary>
    public class ObjectPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _parent;
        private readonly Queue<T> _pool = new Queue<T>();
        private readonly Action<T> _onGet;
        private readonly Action<T> _onReturn;
        private readonly HashSet<T> _activeObjects = new HashSet<T>();

        public int TotalCount => _pool.Count + _activeObjects.Count;
        public int ActiveCount => _activeObjects.Count;
        public int InactiveCount => _pool.Count;

        public ObjectPool(T prefab, int initialCapacity = 10, Transform parent = null, 
                          Action<T> onGet = null, Action<T> onReturn = null)
        {
            _prefab = prefab;
            _parent = parent;
            _onGet = onGet;
            _onReturn = onReturn;

            Prewarm(initialCapacity);
        }

        public void Prewarm(int count)
        {
            if (_prefab == null) return;

            for (int i = 0; i < count; i++)
            {
                T item = CreateNewItem();
                item.gameObject.SetActive(false);
                _pool.Enqueue(item);
            }
        }

        private T CreateNewItem()
        {
            T item = UnityEngine.Object.Instantiate(_prefab, _parent);
            return item;
        }

        public T Get(Vector3 position, Quaternion rotation)
        {
            T item;
            if (_pool.Count > 0)
            {
                item = _pool.Dequeue();
            }
            else
            {
                item = CreateNewItem();
            }

            if (item != null)
            {
                item.transform.position = position;
                item.transform.rotation = rotation;
                item.gameObject.SetActive(true);
                _activeObjects.Add(item);
                _onGet?.Invoke(item);
            }

            return item;
        }

        public T Get()
        {
            return Get(Vector3.zero, Quaternion.identity);
        }

        public void Return(T item)
        {
            if (item == null) return;

            if (_activeObjects.Contains(item))
            {
                _activeObjects.Remove(item);
            }

            _onReturn?.Invoke(item);
            item.gameObject.SetActive(false);
            if (_parent != null && item.transform.parent != _parent)
            {
                item.transform.SetParent(_parent);
            }

            _pool.Enqueue(item);
        }

        public void ReturnAll()
        {
            var activeList = new List<T>(_activeObjects);
            foreach (var item in activeList)
            {
                Return(item);
            }
        }

        public void Clear()
        {
            ReturnAll();
            while (_pool.Count > 0)
            {
                T item = _pool.Dequeue();
                if (item != null)
                {
                    UnityEngine.Object.Destroy(item.gameObject);
                }
            }
            _activeObjects.Clear();
        }
    }
}

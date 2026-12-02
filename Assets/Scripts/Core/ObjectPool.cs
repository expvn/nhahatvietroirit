using System;
using System.Collections.Generic;
using UnityEngine;

namespace RoiRit.Core
{
    /// <summary>
    /// High-performance generic Object Pool for Unity GameObjects and Components.
    /// Supports prewarming as well as adopting pre-placed scene instances.
    /// </summary>
    public class ObjectPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _parent;
        private readonly Queue<T> _pool = new Queue<T>();
        private readonly HashSet<T> _pooledSet = new HashSet<T>();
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

        public void Prewarm(int targetCapacity)
        {
            if (_prefab == null) return;

            while (TotalCount < targetCapacity)
            {
                T item = CreateNewItem();
                item.gameObject.SetActive(false);
                _pool.Enqueue(item);
                _pooledSet.Add(item);
            }
        }

        /// <summary>
        /// Adopts an existing scene child into this pool without instantiating a duplicate.
        /// </summary>
        public void Adopt(T existingItem)
        {
            if (existingItem == null || _pooledSet.Contains(existingItem) || _activeObjects.Contains(existingItem))
                return;

            if (_parent != null && existingItem.transform.parent != _parent)
                existingItem.transform.SetParent(_parent, false);

            existingItem.gameObject.SetActive(false);
            _pool.Enqueue(existingItem);
            _pooledSet.Add(existingItem);
        }

        private T CreateNewItem()
        {
            return UnityEngine.Object.Instantiate(_prefab, _parent);
        }

        public T Get(Vector3 position, Quaternion rotation)
        {
            T item = null;
            while (_pool.Count > 0 && item == null)
            {
                item = _pool.Dequeue();
                _pooledSet.Remove(item);
            }

            if (item == null)
            {
                item = CreateNewItem();
            }

            if (item != null)
            {
                if (_parent != null && item.transform.parent != _parent)
                    item.transform.SetParent(_parent, false);

                item.transform.position = position;
                item.transform.rotation = rotation;
                item.gameObject.SetActive(true);
                _activeObjects.Add(item);
                _onGet?.Invoke(item);
            }

            return item;
        }

        public T Get() => Get(Vector3.zero, Quaternion.identity);

        public void Return(T item)
        {
            if (item == null) return;

            _activeObjects.Remove(item);
            if (_pooledSet.Contains(item)) return;

            _onReturn?.Invoke(item);
            item.gameObject.SetActive(false);

            if (_parent != null && item.transform.parent != _parent)
                item.transform.SetParent(_parent, false);

            _pool.Enqueue(item);
            _pooledSet.Add(item);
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
                    UnityEngine.Object.Destroy(item.gameObject);
            }
            _pooledSet.Clear();
            _activeObjects.Clear();
        }
    }
}

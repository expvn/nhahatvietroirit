using System;
using UnityEngine;

namespace RoiRit.Core
{
    /// <summary>
    /// Non-generic lifecycle helper that resets static singleton state when
    /// Unity enters Play Mode with "Reload Domain" disabled.
    /// </summary>
    internal static class SingletonLifecycle
    {
        public static bool ApplicationIsQuitting { get; internal set; }
        public static event Action OnResetStatics;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnEnterPlayMode()
        {
            ApplicationIsQuitting = false;
            OnResetStatics?.Invoke();
        }
    }

    /// <summary>
    /// Generic MonoBehaviour Singleton base class safe with Fast Enter Play Mode (Reload Domain disabled).
    /// </summary>
    public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T _instance;
        private static readonly object _lock = new object();

        static Singleton()
        {
            SingletonLifecycle.OnResetStatics += () => _instance = null;
        }

        public static T Instance
        {
            get
            {
                if (SingletonLifecycle.ApplicationIsQuitting)
                {
                    return null;
                }

                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = FindAnyObjectByType<T>();

                        if (_instance == null)
                        {
                            var singletonObject = new GameObject(typeof(T).Name);
                            _instance = singletonObject.AddComponent<T>();
                        }
                    }
                    return _instance;
                }
            }
        }

        public static bool HasInstance => _instance != null;

        protected virtual void Awake()
        {
            // Ensure Play Mode reset doesn't accidentally remain flagged if Domain Reload is disabled
            SingletonLifecycle.ApplicationIsQuitting = false;

            if (_instance == null)
            {
                _instance = this as T;
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }

        protected virtual void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

        protected virtual void OnApplicationQuit()
        {
            SingletonLifecycle.ApplicationIsQuitting = true;
        }
    }
}

using UnityEngine;

namespace Systems.Persistence
{
    public abstract class PersistentSingleton<T> : MonoBehaviour where T : Component
    {
        private static T _instance;
        
        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    var objs = FindObjectsOfType<T>();
                    if (objs.Length > 0)
                    {
                        _instance = objs[0];
                        if (objs.Length > 1)
                        {
                            Debug.LogWarning($"More than one {_instance.GetType().Name} in scene, using first one");
                        }
                    }
                    else
                    {
                        GameObject obj = new GameObject();
                        obj.name = typeof(T).Name;
                        _instance = obj.AddComponent<T>();
                    }
                }
                return _instance;
            }
        }

        protected virtual void Awake()
        {
            if (_instance != null && _instance != this)
            {
                DestroyImmediate(gameObject);
                return;
            }
            _instance = GetComponent<T>();
            DontDestroyOnLoad(gameObject);
        }
    }
}

using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Factories
{
    public abstract class ClientFactory<T> where T : class
    {
        protected readonly IObjectResolver _container;
        protected readonly GameObject _prefab;

        public ClientFactory(IObjectResolver container, GameObject prefab)
        {
            _container = container;
            _prefab = prefab;
        }

        public virtual T Create()
        {
            var instance = _container.Instantiate(_prefab);
            if (instance.TryGetComponent(out T component))
            {
                return component;
            }
            else
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError("Prefab does not contain UiWindow component, returning null");
#endif
                return null;
            }
        }

        public virtual T Create(Vector3 position, Quaternion rotation)
        {
            var instance = _container.Instantiate(_prefab, position, rotation);
            if (instance.TryGetComponent(out T component))
            {
                return component;
            }
            else
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError("Prefab does not contain UiWindow component, returning null");
#endif
                return null;
            }
        }

        public virtual T Create(Transform parent)
        {
            var instance = _container.Instantiate(_prefab, parent);
            if (instance.TryGetComponent(out T component))
            {
                return component;
            }
            else
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError("Prefab does not contain UiWindow component, returning null");
#endif
                return null;
            }
        }

        public virtual T Create(Vector3 position, Quaternion rotation, Transform parent)
        {
            var instance = _container.Instantiate(_prefab, position, rotation, parent);
            if (instance.TryGetComponent(out T component))
            {
                return component;
            }
            else
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError("Prefab does not contain UiWindow component, returning null");
#endif
                return null;
            }
        }

        public virtual T Create(Transform parent, bool worldPositionStays = false)
        {
            var instance = _container.Instantiate(_prefab, parent, worldPositionStays);
            if (instance.TryGetComponent(out T component))
            {
                return component;
            }
            else
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError("Prefab does not contain UiWindow component, returning null");
#endif
                return null;
            }
        }
    }
}

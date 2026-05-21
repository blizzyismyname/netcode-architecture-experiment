using UnityEngine;
using VContainer;
using VContainer.Unity;
using Game.Ui;

namespace Game.Factories
{
    public class MainMenuFactory
    {
        private readonly IObjectResolver _container;
        private readonly GameObject _prefab;

        public MainMenuFactory(IObjectResolver container, GameObject prefab)
        {
            _container = container;
            _prefab = prefab;
        }

        public virtual UiWindow Create(Transform parent)
        {
            var instance = _container.Instantiate(_prefab, parent);

            instance.name = "MainMenu";

            if (instance.TryGetComponent(out UiWindow component))
            {
                component.Initialize();
                component.RequestShow();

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
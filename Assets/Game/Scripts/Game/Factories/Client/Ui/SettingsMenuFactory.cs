using UnityEngine;
using VContainer;
using VContainer.Unity;
using Game.Ui;

namespace Game.Factories
{
    public class SettingsMenuFactory
    {
        private readonly IObjectResolver _container;
        private readonly GameObject _prefab;

        public SettingsMenuFactory(IObjectResolver container, GameObject prefab)
        {
            _container = container;
            _prefab = prefab;
        }

        public UiWindow Create(Transform parent)
        {
            var instance = _container.Instantiate(_prefab, parent);

            instance.name = "SettingsMenu";

            if (instance.TryGetComponent(out UiWindow component))
            {
                component.Initialize();
                component.RequestHide();

                return component;
            }
            else
            {
                Console.LogError("Prefab does not contain UiWindow component, returning null");
                return null;
            }
        }
    }
}
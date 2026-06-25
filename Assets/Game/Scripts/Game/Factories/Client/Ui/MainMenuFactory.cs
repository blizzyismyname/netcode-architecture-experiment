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

        public UiWindow Create(Transform parent, UiWindow settingsMenu)
        {
            var instance = _container.Instantiate(_prefab, parent);

            instance.name = "MainMenu";

            if (instance.TryGetComponent(out MainMenuUi component))
            {
                component.Construct(settingsMenu);
                component.Initialize();
                component.RequestShow();

                return component;
            }
            else
            {
                Console.LogError("Prefab does not contain MainMenuUi component, returning null");
                return null;
            }
        }
    }
}
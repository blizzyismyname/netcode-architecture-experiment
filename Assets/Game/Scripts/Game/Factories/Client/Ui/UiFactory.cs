using Game.Ui;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Factories
{
    public class UiFactory<T> where T : UiWindow
    {
        private readonly IObjectResolver _container;

        public UiFactory(IObjectResolver container)
        {
            _container = container;
        }

        public T Create(Transform parent, GameObject prefab, string instanceName)
        {
            var instance = _container.Instantiate(prefab, parent);

            instance.name = instanceName;

            if (instance.TryGetComponent(out T component))
            {
                component.Initialize();
                component.Hide();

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
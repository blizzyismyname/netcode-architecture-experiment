using UnityEngine;
using VContainer;
using Game.Ui;

namespace Game.Factories
{
    public class MainMenuFactory : ClientFactory<UiWindow>
    {
        public MainMenuFactory(IObjectResolver container, GameObject prefab) : base(container, prefab) { }
    }
}
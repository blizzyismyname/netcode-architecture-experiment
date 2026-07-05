using System;
using UnityEngine;
using VContainer;

namespace Root.Scene
{
    public class SceneContext : MonoBehaviour
    {
        public IScopedObjectResolver _container { get; private set; }

        public void Construct(IScopedObjectResolver container)
        {
            _container = container;
        }

        private void OnDestroy()
        {
            _container.Dispose();
        }
    }
}
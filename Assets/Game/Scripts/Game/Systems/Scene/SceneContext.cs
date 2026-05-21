using UnityEngine;
using VContainer;

namespace Game.Systems
{
    public class SceneContext : MonoBehaviour
    {
        public IScopedObjectResolver _container { get; private set; }

        public void Contruct(IScopedObjectResolver container)
        {
            _container = container;
        }
    }
}
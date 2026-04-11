using UnityEngine;

namespace Infrastructure.Factories
{
    [CreateAssetMenu(menuName = "Configs/Infrastructure/Network Prefabs Config", fileName = "NetworkPrefabsConfig")]
    public class NetworkPrefabsConfig : ScriptableObject
    {
        [field: SerializeField] public GameObject PlayerPrefab { get; private set; }
    }
}
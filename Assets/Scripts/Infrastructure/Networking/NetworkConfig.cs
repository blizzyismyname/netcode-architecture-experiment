using UnityEngine;

namespace Infrastructure.Networking
{
    [CreateAssetMenu(menuName = "Configs/Networking/Network Config", fileName = "NetworkConfig")]
    public class NetworkConfig : ScriptableObject
    {
        [field: SerializeField] public int MaxPartyMembers { get; private set; } = 4;
        [field: SerializeField] public float JoinRequestTimeOut { get; private set; } = 5f;
    }
}
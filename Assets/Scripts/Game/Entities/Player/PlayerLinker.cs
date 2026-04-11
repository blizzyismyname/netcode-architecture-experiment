using UnityEngine;

namespace Game.Entities
{
    public class PlayerLinker : MonoBehaviour
    {
        [field: SerializeField] public Transform PlayerTransform { get; private set; }
        [field: SerializeField] public CharacterController CharacterController { get; private set; }
        [field: SerializeField] public PlayerConfig Config { get; private set; }
        [field: SerializeField] public Health Health { get; private set; }
    }
}
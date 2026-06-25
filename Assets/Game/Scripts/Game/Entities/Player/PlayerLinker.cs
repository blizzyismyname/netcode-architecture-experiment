using UnityEngine;
using Game.Common;

namespace Game.Entities
{
    public class PlayerLinker : MonoBehaviour
    {
        [field: SerializeField] public GameObject CameraObject { get; private set; }
        [field: SerializeField] public Transform PlayerTransform { get; private set; }
        [field: SerializeField] public Transform HeadTransform { get; private set; }
        [field: SerializeField] public CharacterController CharacterController { get; private set; }
        [field: SerializeField] public PlayerCameraController PlayerCameraController { get; private set; }
        [field: SerializeField] public PlayerConfig Config { get; private set; }
        [field: SerializeField] public Health Health { get; private set; }
    }
}
using UnityEngine;

namespace Game.Entities
{
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "Configs/Entities/Player")]
    public class PlayerConfig : ScriptableObject
    {
        [field: SerializeField] public float MovementSpeed { get; private set; }
        [field: SerializeField] public float JumpForce { get; private set; }
        [field: SerializeField] public float Gravity { get; private set; } = -9.81f;
        [field: SerializeField] public float GroundedGravity { get; private set; } = -2f;
        [field: SerializeField] public int MaxHealth { get; private set; } = 100;
    }
}
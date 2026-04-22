using UnityEngine;

namespace Game.Entities
{
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "Configs/Entities/Player")]
    public class PlayerConfig : ScriptableObject
    {
        [field: SerializeField] public int MaxHealth { get; private set; } = 100;

        [field: Space]
        [field: Header("Movement")]
        [field: SerializeField] public float WalkMovementSpeed { get; private set; } = 2f;
        [field: SerializeField] public float CrouchMovementSpeed { get; private set; } = 1f;
        [field: SerializeField] public float SprintMovementSpeed { get; private set; } = 3f;
        [field: SerializeField] public float JumpForce { get; private set; } = 2f;
        /// <summary>
        /// Jump buffer time in seconds
        /// </summary>
        [field: SerializeField] public float JumpBufferTime { get; private set; } = 0.3f;
        /// <summary>
        /// Coyote time in seconds
        /// </summary>
        [field: SerializeField] public float CoyoteTime { get; private set; } = 0.2f;


        [field: Space]
        [field: Header("Phisyx")]
        [field: SerializeField] public float Gravity { get; private set; } = -9.81f;
        [field: SerializeField] public float GroundedGravity { get; private set; } = -2f;
        [field: SerializeField] public SurfaceCheckerConfig GroundCheckerConfig { get; private set; }
        [field: SerializeField] public SurfaceCheckerConfig CeilingCheckerConfig { get; private set; }

    }
}
using System;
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
        [field: SerializeField] public float AirborneMaxSpeed { get; private set; } = 0.5f;
        [field: SerializeField] public float InterpolationStep { get; private set; } = 0.5f;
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
        [field: Header("Physix")]
        [field: SerializeField] public float Gravity { get; private set; } = -9.81f;
        [field: SerializeField] public float GroundedGravity { get; private set; } = -2f;
        [field: SerializeField] public SurfaceCheckerConfig GroundCheckerConfig { get; private set; }
        [field: SerializeField] public SurfaceCheckerConfig CeilingCheckerConfig { get; private set; }

        [field: Space]
        [field: Header("Collider settings")]
        [field: SerializeField] public float DefaultColliderHeight { get; private set; }
        [field: SerializeField] public float DefaultColliderYCenter { get; private set; }
        [field: SerializeField] public float CrouchColliderHeight { get; private set; }
        public float CrouchColliderYCenter
        {
            get => DefaultColliderYCenter / DefaultColliderHeight * CrouchColliderHeight;
        }
    }
}
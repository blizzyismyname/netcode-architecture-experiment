using UnityEngine;

namespace Game.Entities
{
    [CreateAssetMenu(menuName = "Configs/Entities/Surface Checker", fileName = "SurfaceCheckerConfig")]
    public class SurfaceCheckerConfig : ScriptableObject
    {
        [field: SerializeField] public LayerMask Mask { get; private set; }
        [field: SerializeField] public Vector3 Origin { get; private set; }
        [field: SerializeField] public Vector3 Direction { get; private set; }
        [field: SerializeField] public float Radius { get; private set; }
        [field: SerializeField] public float MaxDistance { get; private set; }
    }
}
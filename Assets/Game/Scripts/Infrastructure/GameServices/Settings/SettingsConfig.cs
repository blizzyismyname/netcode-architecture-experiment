using UnityEngine;

namespace Infrastructure.GameServices
{
    [CreateAssetMenu(fileName = "SettingsConfig", menuName = "Configs/Settings")]
    public class SettingsConfig : ScriptableObject
    {
        [field: SerializeField] public float DefaultCameraSensetivity { get; private set; }
    }
}

using UnityEngine;

namespace Game.Factories
{
    [CreateAssetMenu(menuName = "Configs/Factories/Ui Prefabs Config", fileName = "UiPrefabsConfig")]
    public class UiPrefabsConfig : ScriptableObject
    {
        [field: SerializeField] public GameObject MainMenuPrefab { get; private set; }
        [field: SerializeField] public GameObject SettingsMenuPrefab { get; private set; }
        [field: SerializeField] public GameObject EscapeMenuPrefab { get; private set; }
        [field: SerializeField] public GameObject PlaceholderPrefab { get; private set; }
        [field: SerializeField] public GameObject MainHUDPrefab { get; private set; }
    }
}

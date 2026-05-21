using Game.Ui;
using UnityEngine;

namespace Game.Factories
{
    [CreateAssetMenu(menuName = "Configs/Factories/Ui Prefabs Config", fileName = "UiPrefabsConfig")]
    public class UiPrefabsConfig : ScriptableObject
    {
        [field: SerializeField] public GameObject MainMenuPrefab { get; private set; }
    }
}

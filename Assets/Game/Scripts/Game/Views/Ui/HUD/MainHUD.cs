using UnityEngine.UIElements;

namespace Game.Ui
{
    public class MainHUD : UiWindow
    {
        private ProgressBar _healthBar;

        public override void Initialize()
        {
            _root = _document.rootVisualElement;

            RegisterVisualElements();
        }

        private void RegisterVisualElements()
        {
            _healthBar = _root.Q<ProgressBar>("HealthBar");
        }

        public void SetHealth(float value)
        {
            if (value < 0)
                return;
            
            _healthBar.value = value;
        }
    }
}
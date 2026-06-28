using System;
using UnityEngine.UIElements;

namespace Game.Ui
{
    public class SettingsMenuUi : UiWindow
    {
        public event Action OnBackButtonClick;
        
        private Button _backButton;

        public override void Initialize()
        {
            base.Initialize();

            RegisterVisualElements();
            RegisterHandlers();
        }

        private void RegisterVisualElements()
        {
            _backButton = _root.Q<Button>("Back");
        }

        private void RegisterHandlers()
        {
            _backButton.clicked += HandleBackButtonClick;
        }

        private void HandleBackButtonClick()
        {
            OnBackButtonClick?.Invoke();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            UnregisterHandlers();
        }

        private void UnregisterHandlers()
        {
            _backButton.clicked -= HandleBackButtonClick;
        }
    }
}

using UnityEngine.UIElements;

namespace Game.Ui
{
    public class SettingsMenuUi : UiWindow
    {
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
            RequestHide();
        }

        protected override void OnDestroy()
        {
            UnregisterHandlers();

            base.OnDestroy();
        }

        private void UnregisterHandlers()
        {
            _backButton.clicked -= HandleBackButtonClick;
        }
    }
}

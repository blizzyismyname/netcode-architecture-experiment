using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Ui
{
    public class EscapeMenuUi : UiWindow
    {
        private Button _resumeButton;
        private Button _settingsButton;
        private Button _exitGameButton;

        public override void Initialize()
        {
            var root = _document.rootVisualElement;

            RegisterVisualElements(root);
            RegisterHandlers();
        }

        private void RegisterVisualElements(VisualElement root)
        {
            _resumeButton = root.Q<Button>("Resume");
            _settingsButton = root.Q<Button>("Settings");
            _exitGameButton = root.Q<Button>("ExitGame");
        }

        private void RegisterHandlers()
        {
            _resumeButton.clicked += HandleResumeButtonClick;
        }

        private void HandleResumeButtonClick()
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
            _resumeButton.clicked -= HandleResumeButtonClick;
        }
    }
}

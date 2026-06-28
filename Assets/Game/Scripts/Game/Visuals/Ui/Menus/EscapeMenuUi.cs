using System;
using UnityEngine.UIElements;

namespace Game.Ui
{
    public class EscapeMenuUi : UiWindow
    {
        public event Action OnResumeButtonClick;
        public event Action OnSettingsButtonClick;
        public event Action OnExitGameButtonClick;
        
        private Button _resumeButton;
        private Button _settingsButton;
        private Button _exitGameButton;

        public override void Initialize()
        {
            _root = _document.rootVisualElement;

            RegisterVisualElements(_root);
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
            _settingsButton.clicked +=  HandleSettingsButtonClick;
            _exitGameButton.clicked += HandleExitGameButtonClick;
        }

        private void HandleResumeButtonClick()
        {
            OnResumeButtonClick?.Invoke();
        }

        private void HandleSettingsButtonClick()
        {
            OnSettingsButtonClick?.Invoke();
        }

        private void HandleExitGameButtonClick()
        {
            OnExitGameButtonClick?.Invoke();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            UnregisterHandlers();
        }

        private void UnregisterHandlers()
        {
            _resumeButton.clicked -= HandleResumeButtonClick;
            _settingsButton.clicked -=  HandleSettingsButtonClick;
            _exitGameButton.clicked -= HandleExitGameButtonClick;
        }
    }
}

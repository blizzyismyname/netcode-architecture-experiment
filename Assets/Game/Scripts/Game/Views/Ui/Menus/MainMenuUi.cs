using System;
using UnityEngine.UIElements;

namespace Game.Ui
{
    public class MainMenuUi : UiWindow
    {
        public event Action OnStartHostClick;
        public event Action OnConnectButtonClick;
        public event Action OnStartSingleplayerClick;
        public event Action OnSettingsButtonClick;

        public TextField IpField { get; private set; }
        public TextField PortField { get; private set; }
        private Button _startHostButton;
        private Button _connectButton;
        private Button _startSinglePlayerButton;
        private Button _settingsButton;

        public override void Initialize()
        {
            base.Initialize();

            RegisterVisualElements();
            RegisterHandlers();
        }

        private void RegisterVisualElements()
        {
            IpField = _root.Q<TextField>("IpField");
            PortField = _root.Q<TextField>("PortField");

            _startHostButton = _root.Q<Button>("StartHost");
            _connectButton = _root.Q<Button>("Connect");
            _startSinglePlayerButton = _root.Q<Button>("StartSinglePlayer");
            _settingsButton = _root.Q<Button>("Settings");
        }

        private void RegisterHandlers()
        {
            _startHostButton.clicked += HandleStartHostClick;
            _connectButton.clicked += HandleStartClientClick;
            _startSinglePlayerButton.clicked += HandleStartSinglePlayerClick;
            _settingsButton.clicked += HandleSettingsClick;
        }

        private void HandleStartHostClick()
        {
            OnStartHostClick?.Invoke();
        }

        private void HandleStartClientClick()
        {
            OnConnectButtonClick?.Invoke();
        }

        private void HandleStartSinglePlayerClick()
        {
            OnStartSingleplayerClick?.Invoke();
        }

        private void HandleSettingsClick()
        {
            OnSettingsButtonClick?.Invoke();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            UnregisterHandlers();
        }

        private void UnregisterHandlers()
        {
            _startHostButton.clicked -= HandleStartHostClick;
            _connectButton.clicked -= HandleStartClientClick;
            _startSinglePlayerButton.clicked -= HandleStartSinglePlayerClick;
            _settingsButton.clicked -= HandleSettingsClick;
        }
    }
}
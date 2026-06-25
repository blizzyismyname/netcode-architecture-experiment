using Game.Systems;
using Unity.Netcode.Transports.UTP;
using UnityEngine.UIElements;
using VContainer;

namespace Game.Ui
{
    public class MainMenuUi : UiWindow
    {
        [Inject] private UnityTransport _unityTransport;
        [Inject] private GameStarter _gameStarter;

        private UiWindow _settingsMenu;

        private TextField _ipField;
        private TextField _portField;
        private Button _startHostButton;
        private Button _connectButton;
        private Button _startSinglePlayerButton;
        private Button _settingsButton;

        public void Construct(UiWindow settingsMenu)
        {
            _settingsMenu = settingsMenu;
        }

        public override void Initialize()
        {
            base.Initialize();

            RegisterVisualElements();
            RegisterHandlers();
        }

        private void RegisterVisualElements()
        {
            _ipField = _root.Q<TextField>("IpField");
            _portField = _root.Q<TextField>("PortField");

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
            _unityTransport.ConnectionData.Address = _ipField.text;
            _unityTransport.ConnectionData.Port = ushort.Parse(_portField.text);
            _gameStarter.StartAsHost();
        }

        private void HandleStartClientClick()
        {
            _unityTransport.ConnectionData.Address = _ipField.text;
            _unityTransport.ConnectionData.Port = ushort.Parse(_portField.text);
            _gameStarter.StartAsClient();
        }

        private void HandleStartSinglePlayerClick()
        {
            _gameStarter.StartAsSingleplayer();
        }

        private void HandleSettingsClick()
        {
            _settingsMenu.RequestShow();
        }

        protected override void OnDestroy()
        {
            UnregisterHandlers();

            base.OnDestroy();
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
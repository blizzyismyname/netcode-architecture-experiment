using Game.Systems;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer;

namespace Game.Ui
{
    public class MainMenuUi : UiWindow
    {
        [Inject] private UnityTransport _unityTransport;
        [Inject] private NetworkFacade _networkFacede;

        [SerializeField] private UIDocument _document;

        private TextField _ipField;
        private TextField _portField;
        private Button _startHostButton;
        private Button _connectButton;
        private Button _startSinglePlayerButton;
        private Button _settingsButton;

        public override void Initialize()
        {
            var root = _document.rootVisualElement;

            RegisterVisualElements(root);
            RegisterHandlers();
        }

        private void RegisterVisualElements(VisualElement root)
        {
            _ipField = root.Q<TextField>("IpField");
            _portField = root.Q<TextField>("PortField");

            _startHostButton = root.Q<Button>("StartHost");
            _connectButton = root.Q<Button>("Connect");
            _startSinglePlayerButton = root.Q<Button>("StartSinglePlayer");
            _settingsButton = root.Q<Button>("Settings");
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
            _networkFacede.RequestMultiPlayerHostStart();
        }

        private void HandleStartClientClick()
        {
            _networkFacede.RequestClientStart();
        }

        private void HandleStartSinglePlayerClick()
        {
            _networkFacede.RequestSinglePlayerHostStart();
        }

        private void HandleSettingsClick()
        {

        }

        protected override void OnDisable()
        {
            UnregisterHandlers();

            base.OnDisable();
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
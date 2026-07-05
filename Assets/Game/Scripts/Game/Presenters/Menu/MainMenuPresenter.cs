using System;
using Game.Systems;
using Game.Ui;
using Unity.Netcode.Transports.UTP;
using VContainer;

namespace Game.Presenters
{
    public sealed class MainMenuPresenter : Presenter<MainMenuUi>
    {
        [Inject] private UnityTransport _transport;
        [Inject] private GameStarter _gameStarter;
        
        public event Action OnSettingsButtonClick;
        
        public void Construct(MainMenuUi uiWindow)
        {
            _uiWindow = uiWindow;
        }
        
        #region HandlersAndRegistration
        
        protected override void RegisterHandlers()
        {
            _uiWindow.OnConnectButtonClick += HandleConnectButtonClick;
            _uiWindow.OnStartHostClick += HandleStartHostButtonClick;
            _uiWindow.OnStartSingleplayerClick += HandleStartSingleplayerClick;
            _uiWindow.OnSettingsButtonClick += HandleSettingsButtonClick;
        }
        
        private void HandleStartHostButtonClick()
        {
            _transport.ConnectionData.Address = _uiWindow.IpField.text;
            _transport.ConnectionData.Port = ushort.Parse(_uiWindow.PortField.text);
            
            _gameStarter.StartAsHost();
        }

        private void HandleConnectButtonClick()
        {
            _transport.ConnectionData.Address = _uiWindow.IpField.text;
            _transport.ConnectionData.Port = ushort.Parse(_uiWindow.PortField.text);
            
            _gameStarter.StartAsClient();
        }

        private void HandleStartSingleplayerClick()
        {
            _gameStarter.StartAsSingleplayer();
        }
        
        private void HandleSettingsButtonClick()
        {
            OnSettingsButtonClick?.Invoke();
        }
        
        protected override void UnregisterHandlers()
        {
            base.UnregisterHandlers();
            
            _uiWindow.OnConnectButtonClick -= HandleConnectButtonClick;
            _uiWindow.OnStartHostClick -= HandleStartHostButtonClick;
            _uiWindow.OnStartSingleplayerClick -= HandleStartSingleplayerClick;
            _uiWindow.OnSettingsButtonClick -= HandleSettingsButtonClick;
        }
        
        #endregion
    }
}
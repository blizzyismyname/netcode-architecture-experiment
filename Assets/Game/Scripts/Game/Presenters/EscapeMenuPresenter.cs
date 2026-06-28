using System;
using Game.Ui;

namespace Game.Presenters
{
    public class EscapeMenuPresenter : Presenter<EscapeMenuUi>
    {
        public event Action OnResumeButtonClick;
        public event Action OnSettingsButtonClick;

        #region HandlersAndRegistration
        
        protected override void RegisterHandlers()
        {
            base.RegisterHandlers();
            
            _uiWindow.OnResumeButtonClick += HandleResumeButtonClick;
            _uiWindow.OnSettingsButtonClick += HandleSettingsButtonClick;
            _uiWindow.OnExitGameButtonClick += HandleExitGameButtonClick;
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
            //TODO: complete method
        }

        private void UnregisterHandlers()
        {
            base.UnregisterHandlers();
            
            _uiWindow.OnResumeButtonClick -= HandleResumeButtonClick;
            _uiWindow.OnSettingsButtonClick -= HandleSettingsButtonClick;
            _uiWindow.OnExitGameButtonClick -= HandleExitGameButtonClick;
        }

        #endregion

        private void OnDestroy()
        {
            UnregisterHandlers();
        }
    }
}
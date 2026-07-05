using System;
using Game.Ui;

namespace Game.Presenters
{
    public sealed class EscapeMenuPresenter : Presenter<EscapeMenuUi>
    {
        public event Action OnResumeButtonClick;
        public event Action OnSettingsButtonClick;

        public void Construct(EscapeMenuUi uiWindow)
        {
            _uiWindow = uiWindow;
        }
        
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

        protected override void UnregisterHandlers()
        {
            base.UnregisterHandlers();
            
            _uiWindow.OnResumeButtonClick -= HandleResumeButtonClick;
            _uiWindow.OnSettingsButtonClick -= HandleSettingsButtonClick;
            _uiWindow.OnExitGameButtonClick -= HandleExitGameButtonClick;
        }

        #endregion
    }
}
using System;
using Game.Ui;

namespace Game.Presenters
{
    public sealed class SettingsMenuPresenter : Presenter<SettingsMenuUi>
    {
        public event Action OnBackButtonClick;

        public void Construct(SettingsMenuUi uiWindow)
        {
            _uiWindow = uiWindow;
        }
        
        #region HandlersAndRegistration
        
        protected override void RegisterHandlers()
        {
            base.RegisterHandlers();
            
            _uiWindow.OnBackButtonClick += HandleBackButtonClick;
        }

        private void HandleBackButtonClick()
        {
            OnBackButtonClick?.Invoke();
        }

        protected override void UnregisterHandlers()
        {
            base.UnregisterHandlers();

            _uiWindow.OnBackButtonClick -= HandleBackButtonClick;
        }

        #endregion
    }
}
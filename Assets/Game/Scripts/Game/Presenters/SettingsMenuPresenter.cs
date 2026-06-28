using System;
using Game.Ui;

namespace Game.Presenters
{
    public class SettingsMenuPresenter : Presenter<SettingsMenuUi>
    {
        public event Action OnBackButtonClick;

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
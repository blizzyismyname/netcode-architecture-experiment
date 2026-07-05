using UnityEngine;

namespace Game.Presenters
{
    public sealed class MainMenuPresenterCoordinator : MonoBehaviour
    {
        private MainMenuPresenter _mainMenuPresenter;
        private SettingsMenuPresenter _settingsMenuPresenter;

        public void Construct(MainMenuPresenter mainMenuPresenter, SettingsMenuPresenter settingsMenuPresenter)
        {
            _mainMenuPresenter = mainMenuPresenter;
            _settingsMenuPresenter = settingsMenuPresenter;
        }

        public void Initialize()
        {
            RegisterHandlers();
        }

        #region HandlersAndRegistration

        private void RegisterHandlers()
        {
            _settingsMenuPresenter.OnEscape += HandleSettingsMenuExit;
            _settingsMenuPresenter.OnBackButtonClick += HandleSettingsMenuExit;
            
            _mainMenuPresenter.OnSettingsButtonClick += HandleSettingsButtonClick;
        }

        private void HandleSettingsMenuExit()
        {
            _mainMenuPresenter.ShowUi();
            _settingsMenuPresenter.HideUi();
            
            _mainMenuPresenter.SetFocused();
        }

        private void HandleSettingsButtonClick()
        {
            _settingsMenuPresenter.ShowUi();
            _mainMenuPresenter.HideUi();
            
            _settingsMenuPresenter.SetFocused();
        }

        private void UnregisterHandlers()
        {
            if (_settingsMenuPresenter != null)
            {
                _settingsMenuPresenter.OnEscape -= HandleSettingsMenuExit;
                _settingsMenuPresenter.OnBackButtonClick -= HandleSettingsMenuExit;
            }
            if (_mainMenuPresenter != null)
            {
                _mainMenuPresenter.OnSettingsButtonClick -= HandleSettingsButtonClick;
            }
        }

        #endregion

        private void OnDestroy()
        {
            UnregisterHandlers();
        }
    }
}
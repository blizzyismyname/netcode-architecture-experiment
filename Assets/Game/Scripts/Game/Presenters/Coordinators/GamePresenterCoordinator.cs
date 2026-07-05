using UnityEngine;

namespace Game.Presenters
{
    public sealed class GamePresenterCoordinator : MonoBehaviour
    {
        private EscapeMenuPresenter _escapeMenuPresenter;
        private SettingsMenuPresenter _settingsMenuPresenter;
        private PlaceholderPresenter _placeholderPresenter;

        public void Construct(
            EscapeMenuPresenter escapeMenuPresenter,
            SettingsMenuPresenter settingsMenuPresenter,
            PlaceholderPresenter placeholderPresenter)
        {
            _escapeMenuPresenter = escapeMenuPresenter;
            _settingsMenuPresenter = settingsMenuPresenter;
            _placeholderPresenter = placeholderPresenter;
        }

        public void Initialize()
        {
            RegisterHandlers();
        }

        #region HandlersAndRegistration

        private void RegisterHandlers()
        {
            _placeholderPresenter.OnEscape += HandlePlaceholderOnEscape;

            _escapeMenuPresenter.OnEscape += HandleEscapeMenuExit;
            _escapeMenuPresenter.OnResumeButtonClick += HandleEscapeMenuExit;
            _escapeMenuPresenter.OnSettingsButtonClick += HandleSettingsButtonClick;

            _settingsMenuPresenter.OnBackButtonClick += HandleSettingsMenuExit;
            _settingsMenuPresenter.OnEscape += HandleSettingsMenuExit;
        }

        private void HandlePlaceholderOnEscape()
        {
            _escapeMenuPresenter.ShowUi();
            _placeholderPresenter.HideUi();

            _escapeMenuPresenter.SetFocused();
        }

        private void HandleEscapeMenuExit()
        {
            _placeholderPresenter.ShowUi();
            _escapeMenuPresenter.HideUi();

            _placeholderPresenter.SetFocused();
        }

        private void HandleSettingsMenuExit()
        {
            _escapeMenuPresenter.ShowUi();
            _settingsMenuPresenter.HideUi();

            _escapeMenuPresenter.SetFocused();
        }

        private void HandleSettingsButtonClick()
        {
            _settingsMenuPresenter.ShowUi();
            _escapeMenuPresenter.HideUi();

            _settingsMenuPresenter.SetFocused();
        }

        private void UnregisterHandlers()
        {
            if (_placeholderPresenter != null)
            {
                _placeholderPresenter.OnEscape -= HandlePlaceholderOnEscape;
            }
            if (_escapeMenuPresenter != null)
            {
                _escapeMenuPresenter.OnEscape -= HandleEscapeMenuExit;
                _escapeMenuPresenter.OnResumeButtonClick -= HandleEscapeMenuExit;
                _escapeMenuPresenter.OnSettingsButtonClick -= HandleSettingsButtonClick;
            }
            if (_settingsMenuPresenter != null)
            {
                _settingsMenuPresenter.OnBackButtonClick -= HandleSettingsMenuExit;
                _settingsMenuPresenter.OnEscape -= HandleSettingsMenuExit;
            }
        }

        #endregion

        private void OnDestroy()
        {
            UnregisterHandlers();
        }
    }
}
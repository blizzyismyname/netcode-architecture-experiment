using System;
using Game.Ui;
using Infrastructure.GameServices;
using UnityEngine;
using VContainer;

namespace Game.Presenters
{
    public abstract class Presenter<T> : MonoBehaviour where T : UiWindow 
    {
        public event Action OnEscape;
        public event Action OnBeforeDestroy;
        
        [Inject] protected UiController _uiController;
        
        protected T _uiWindow;
        
        public void Construct(T uiWindow)
        {
            _uiWindow = uiWindow;
        }

        public virtual void Initialize()
        {
            RegisterHandlers();
        }
        
        public void ShowUi()
        {
            _uiController.ShowUi(_uiWindow);
        }
        
        public void ToggleUi()
        {
            _uiController.ToggleUi(_uiWindow);
        }
        
        public void HideUi()
        {
            _uiController.HideUi(_uiWindow);
        }

        public void SetFocused()
        {
            _uiController.SetFocusedWindow(_uiWindow);
        }

        #region HandlersAndRegistration

        protected virtual void RegisterHandlers()
        {
            _uiWindow.OnEscape += HandleEscape;
            _uiWindow.OnBeforeDestroy += HandleOnBeforeDestroy;
        }
        
        private void HandleEscape()
        {
            OnEscape?.Invoke();
        }

        private void HandleOnBeforeDestroy()
        {
            OnBeforeDestroy?.Invoke();
            
            if (_uiWindow.Active)
                HideUi();
        }

        protected virtual void UnregisterHandlers()
        {
            if (_uiController == null)
                return;
            
            _uiWindow.OnEscape -= HandleEscape;
            _uiWindow.OnBeforeDestroy -= HandleOnBeforeDestroy;
        }

        #endregion
        
        protected void OnDestroy()
        {
            HandleOnBeforeDestroy();
            UnregisterHandlers();
        }
    }
}
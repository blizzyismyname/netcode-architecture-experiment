using Infrastructure.Events;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VContainer.Unity;

namespace Infrastructure.GameServices
{
    public class UiController : IInitializable
    {
        private readonly UiEventBus _eventBus;

        private Dictionary<string, IUiWindow> _openedWindows = new Dictionary<string, IUiWindow>(16);

        public UiController(UiEventBus uiEventBus)
        {
            _eventBus = uiEventBus;
        }

        public void Initialize()
        {
            _eventBus.Subscribe<RequestShowUiEvent>(HandleShowUiEvent);
            _eventBus.Subscribe<RequestToggleUiEvent>(HandleToggleUiEvent);
            _eventBus.Subscribe<RequestHideUiEvent>(HandleHideUiEvent);
        }

        private void HandleShowUiEvent(RequestShowUiEvent showUiEvent)
        {
            ShowUi(showUiEvent.UiWindow);
        }

        private void HandleToggleUiEvent(RequestToggleUiEvent showUiEvent)
        {
            ToggleUi(showUiEvent.UiWindow);
        }

        private void HandleHideUiEvent(RequestHideUiEvent hideUiEvent)
        {
            HideUi(hideUiEvent.UiWindow);
        }

        private void ShowUi(IUiWindow uiWindow)
        {
            if (_openedWindows.ContainsKey(uiWindow.Id))
                return;

            uiWindow.Show();
            _openedWindows.Add(uiWindow.Id, uiWindow);

            UpdateCursor();
        }

        private void ToggleUi(IUiWindow uiWindow)
        {
            uiWindow.Toggle();

            if (uiWindow.Active)
                _openedWindows.Add(uiWindow.Id, uiWindow);
            else
                _openedWindows.Remove(uiWindow.Id);

            UpdateCursor();
        }

        private void HideUi(IUiWindow uiWindow)
        {
            uiWindow.Hide();
            _openedWindows.Remove(uiWindow.Id);

            UpdateCursor();
        }

        private void UpdateCursor()
        {
            bool lastState = Cursor.lockState == CursorLockMode.Locked ? true : false;
            bool currentState = _openedWindows.Values.Any(x => x.RequiresCursor);

            if (lastState != currentState && currentState)
            {
                Cursor.lockState = CursorLockMode.None;
                _eventBus.Publish(new CursorUnlockedEvent());
            }
            else if (lastState != currentState)
            {
                Cursor.lockState = CursorLockMode.Locked;
                _eventBus.Publish(new CursorLockedEvent());
            }
        }
    }
}

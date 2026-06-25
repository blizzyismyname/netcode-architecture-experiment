using Infrastructure.Events;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Infrastructure.GameServices
{
    public class UiController
    {
        private readonly UiEventBus _eventBus;

        private readonly Dictionary<string, IUiWindow> _openedWindows = new(16);

        public UiController(UiEventBus uiEventBus)
        {
            _eventBus = uiEventBus;
        }

        public void ShowUi(IUiWindow uiWindow)
        {
            if (_openedWindows.ContainsKey(uiWindow.Id))
                return;

            Console.LogInfo($"Showing ui window with id: {uiWindow.Id}");
            uiWindow.Show();
            _openedWindows.Add(uiWindow.Id, uiWindow);

            UpdateCursor();
        }

        public void ToggleUi(IUiWindow uiWindow)
        {
            Console.LogInfo($"Tggling ui window with id: {uiWindow.Id}");

            uiWindow.Toggle();

            if (uiWindow.Active)
                _openedWindows.Add(uiWindow.Id, uiWindow);
            else
                _openedWindows.Remove(uiWindow.Id);

            UpdateCursor();
        }

        public void HideUi(IUiWindow uiWindow)
        {
            Console.LogInfo($"Hiding ui window with id: {uiWindow.Id}");
            uiWindow.Hide();
            _openedWindows.Remove(uiWindow.Id);

            UpdateCursor();
        }

        private void UpdateCursor()
        {
            bool lastState = Cursor.lockState == CursorLockMode.Locked;
            bool currentState = _openedWindows.Values.Any(x => x.RequiresCursor);

            if (lastState != currentState)
                return;

            if (currentState)
            {
                Cursor.lockState = CursorLockMode.None;
                _eventBus.Publish(new CursorUnlockedEvent());

                Console.LogInfo("Unlocking cursor");
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                _eventBus.Publish(new CursorLockedEvent());

                Console.LogInfo("Locking cursor");
            }
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using VContainer.Unity;

namespace Infrastructure.GameServices
{
    public class UiController : IInitializable
    {
        private readonly CursorController _cursorController;
        private readonly UiInput _uiInput;

        private readonly Dictionary<string, IUiWindow> _openedWindows = new(16);

        private IUiWindow _focusedWindow;

        public UiController(CursorController cursorController, UiInput uiInput)
        {
            _cursorController = cursorController;
            _uiInput = uiInput;
        }

        public void Initialize()
        {
            RegisterHandlers();
        }

        private void RegisterHandlers()
        {
            _uiInput.OnEscPressed += HandleOnEscapePressed;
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
            Console.LogInfo($"Toggling ui window with id: {uiWindow.Id}");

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

        private void HandleOnEscapePressed()
        {
            _focusedWindow?.HandleOnEscapePressed();
        }

        public void SetFocusedWindow(IUiWindow uiWindow)
        {
            Console.LogInfo($"Setting focused window with id: {uiWindow.Id}");
            
            _focusedWindow = uiWindow;
        }

        private void UpdateCursor()
        {
            bool shouldLock = !_openedWindows.Values.Any(x => x.RequiresCursor);

            if (shouldLock)
                _cursorController.LockCursor();
            else
                _cursorController.UnlockCursor();
        }
    }
}

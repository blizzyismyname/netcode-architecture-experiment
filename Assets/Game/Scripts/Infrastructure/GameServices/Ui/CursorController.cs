using Infrastructure.Events;
using UnityEngine;

namespace Infrastructure.GameServices
{
    public class CursorController
    {
        private readonly UiEventBus _uiEventBus;

        public bool CursorLocked => Cursor.lockState == CursorLockMode.Locked;

        public CursorController(UiEventBus eventBus)
        {
            _uiEventBus = eventBus;
        }

        public void UnlockCursor()
        {
            if (!CursorLocked)
                return;

            Cursor.lockState = CursorLockMode.None;

            Console.LogInfo("Unlocking cursor");
            _uiEventBus.Publish(new CursorUnlockedEvent());
        }

        public void LockCursor()
        {
            if (CursorLocked)
                return;

            Cursor.lockState = CursorLockMode.Locked;

            Console.LogInfo("Locking cursor");
            _uiEventBus.Publish(new CursorLockedEvent());
        }

        public void ToggleLock()
        {
            Cursor.lockState = CursorLocked ? CursorLockMode.None : CursorLockMode.Locked;

            if (CursorLocked)
            {
                Console.LogInfo("Locking cursor");
                _uiEventBus.Publish(new CursorLockedEvent());
            }
            else
            {
                Console.LogInfo("Unlocking cursor");
                _uiEventBus.Publish(new CursorUnlockedEvent());
            }
        }
    }
}
using Infrastructure.EventBus;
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

            Console.Log("Unlocking cursor");
            _uiEventBus.Publish(new CursorUnlockedEvent());
        }

        public void LockCursor()
        {
            if (CursorLocked)
                return;

            Cursor.lockState = CursorLockMode.Locked;

            Console.Log("Locking cursor");
            _uiEventBus.Publish(new CursorLockedEvent());
        }

        public void ToggleLock()
        {
            Cursor.lockState = CursorLocked ? CursorLockMode.None : CursorLockMode.Locked;

            if (CursorLocked)
            {
                Console.Log("Locking cursor");
                _uiEventBus.Publish(new CursorLockedEvent());
            }
            else
            {
                Console.Log("Unlocking cursor");
                _uiEventBus.Publish(new CursorUnlockedEvent());
            }
        }
    }
}
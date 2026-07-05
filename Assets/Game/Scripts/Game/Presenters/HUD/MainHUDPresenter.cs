using Game.Common;
using Game.Ui;

namespace Game.Presenters.HUD
{
    public class MainHUDPresenter : Presenter<MainHUD>
    {
        private Health _playerHealth;
        
        public void Construct(MainHUD uiWindow, Health health)
        {
            _uiWindow = uiWindow;
        }

        protected override void RegisterHandlers()
        {
            base.RegisterHandlers();
            
            _playerHealth.OnHealthChange += HandleHealthChanged;
        }

        private void HandleHealthChanged(int oldHealth, int newHealth)
        {
            var healthProgress = newHealth / _playerHealth.MaxHealth * 100;
            
            _uiWindow.SetHealth(healthProgress);
        }

        protected override void UnregisterHandlers()
        {
            if (_playerHealth != null)
            {
                _playerHealth.OnHealthChange -= HandleHealthChanged;
            }
            
            base.UnregisterHandlers();
        }
    }
}
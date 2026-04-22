using System;
using Unity.Netcode;
using UnityEngine;

namespace Game.Entities
{
    public class Health : NetworkBehaviour
    {
        public readonly int MaxHealth;

        public event Action<int, int> OnHealthChange;
        public event Action OnDeath;

        private NetworkVariable<int> _maxHealth = new NetworkVariable<int>(writePerm: NetworkVariableWritePermission.Server);
        private NetworkVariable<int> _currentHealth = new NetworkVariable<int>(writePerm: NetworkVariableWritePermission.Server);

        public bool IsAlive => _currentHealth.Value > 0;

        public void Initialize(int maxHealth)
        {
            if (IsHost)
            {
                _currentHealth.Value = maxHealth;
                _maxHealth.Value = maxHealth;
            }

            _currentHealth.OnValueChanged += HandleHealthChanged;
        }

        private void HandleHealthChanged(int oldVal, int newVal)
        {
            OnHealthChange?.Invoke(oldVal, newVal);

            if (newVal <= 0)
            {
                OnDeath?.Invoke();
            }
        }

        public void ReduceHPRpc(int amount)
        {
            if (amount < 0 || !IsAlive) return;

            int newHealth = Mathf.Max(0, _currentHealth.Value - amount);

            _currentHealth.Value = newHealth;
        }

        public void IncreaseHPRpc(int amount)
        {
            if (amount < 0 || !IsAlive) return;

            int newHealth = Mathf.Min(_maxHealth.Value, _currentHealth.Value + amount);
            _currentHealth.Value = newHealth;
        }
    }
}

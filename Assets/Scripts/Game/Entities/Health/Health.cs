using System;

namespace Game.Entities
{
    public class Health
    {
        public event Action<int> OnHealthChange;
        public event Action OnDeath;

        public int HP { get; private set; }
        public readonly int MaxHealth;
        public bool IsAlive { get; private set; }

        public Health(int maxHP)
        {
            MaxHealth = maxHP;
            HP = maxHP;
        }

        public void ReduceHP(int amount)
        {
            if (amount < 0) return;

            if (amount > HP)
            {
                HP = 0;
            }
            else
            {
                HP -= amount;
            }

            OnHealthChange?.Invoke(HP);

            if (HP <= 0)
            {
                OnDeath?.Invoke();
            }
        }

        public void IncreseHP(int amount)
        {
            if (amount < 0) return;

            if (amount > MaxHealth)
            {
                HP = MaxHealth;
            }
            else
            {
                HP += amount;
            }

            OnHealthChange?.Invoke(HP);
        }
    }
}

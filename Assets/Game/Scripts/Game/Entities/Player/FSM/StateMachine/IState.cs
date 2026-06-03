using Infrastructure.GameServices;

namespace StateMachine
{
    public interface IState
    {
        /// <summary>
        /// Tells if state is satisfied and can exit
        /// </summary>
        bool IsSatisfied { get; }
        void Enter();
        void Tick(PlayerInputSnapshot inputSnapshot);
        void Exit();
    }
}

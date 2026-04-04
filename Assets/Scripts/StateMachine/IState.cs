namespace StateMachine
{
    public interface IState
    {
        /// <summary>
        /// Tells if state is satisfied and can exit
        /// </summary>
        bool IsSatisfied { get; }
        void Enter();
        void Tick();
        void Exit();
    }
}

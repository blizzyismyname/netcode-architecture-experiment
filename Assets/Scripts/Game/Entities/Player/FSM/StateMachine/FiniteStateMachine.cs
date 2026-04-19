using Infrastructure.Input;
using System;
using System.Collections.Generic;

namespace StateMachine
{
    public class FiniteStateMachine
    {
        private readonly Dictionary<Type, IState> _states;
        private readonly List<Transition> _transitions;

        public event Action<Type> OnStateChange;

        private IState _currentStateRealization;
        private Type _currentState;

        public FiniteStateMachine(Dictionary<Type, IState> states, List<Transition> transitions)
        {
            _states = states;
            _transitions = transitions;
        }

        public void SetInitialState(Type state)
        {
            _currentStateRealization = _states.GetValueOrDefault(state);
            _currentStateRealization.Enter();
            _currentState = state;
        }

        public void Tick(InputSnapshot inputSnapshot)
        {
            _currentStateRealization.Tick(inputSnapshot);

            var state = SelectNextState(inputSnapshot);

            if (state.Item2 != _currentState)
                TransitionTo(state.Item1, state.Item2);
        }

        private (IState, Type) SelectNextState(InputSnapshot inputSnapshot)
        {
            if (!_currentStateRealization.IsSatisfied)
                return (_currentStateRealization, _currentState);

            var nextState = _currentState;
            var nextStateRelization = _currentStateRealization;
            int priority = int.MinValue;

            foreach (var transition in _transitions)
            {
                if (!transition.IsSatisfied(inputSnapshot))
                    continue;

                if (!transition.From.Contains(_currentState))
                    continue;

                if (_states.TryGetValue(transition.To, out var state) && transition.Priority > priority)
                {
                    nextState = transition.To;
                    nextStateRelization = state;
                    priority = transition.Priority;
                }
            }

            return (nextStateRelization, nextState);
        }

        private void TransitionTo(IState stateRealization, Type state)
        {
            _currentStateRealization?.Exit();
            _currentStateRealization = stateRealization;
            _currentState = state;
            _currentStateRealization?.Enter();
            OnStateChange?.Invoke(state);
        }
    }
}

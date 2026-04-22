using Infrastructure.Input;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace StateMachine
{
    public class FiniteStateMachine
    {
        private readonly Dictionary<States, IState> _states;
        private readonly List<Transition> _transitions;

        public event Action<States> OnStateChange;

        public States State { get; private set; }
        private IState _currentStateRealization;

        public FiniteStateMachine(Dictionary<States, IState> states, List<Transition> transitions)
        {
            _states = states;
            _transitions = transitions;
        }

        public void SetInitialState(States state)
        {
            _currentStateRealization = _states.GetValueOrDefault(state);
            _currentStateRealization.Enter();
            State = state;
        }

        public void Tick(InputSnapshot inputSnapshot)
        {
            _currentStateRealization.Tick(inputSnapshot);

            var state = SelectNextState(inputSnapshot);

            if (state.Item2 != State)
                TransitionTo(state.Item1, state.Item2);
        }

        private (IState, States) SelectNextState(InputSnapshot inputSnapshot)
        {
            if (!_currentStateRealization.IsSatisfied)
                return (_currentStateRealization, State);

            var nextState = State;
            var nextStateRelization = _currentStateRealization;
            int priority = int.MinValue;

            foreach (var transition in _transitions)
            {
                if (!transition.IsSatisfied(inputSnapshot))
                    continue;

                if (!transition.From.Contains(State))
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

        private void TransitionTo(IState stateRealization, States state)
        {
            _currentStateRealization?.Exit();
            _currentStateRealization = stateRealization;
            State = state;
            _currentStateRealization?.Enter();
            OnStateChange?.Invoke(state);
        }
    }
}

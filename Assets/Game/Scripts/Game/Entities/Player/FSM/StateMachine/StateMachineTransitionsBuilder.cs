using Infrastructure.GameServices;
using System;
using System.Collections.Generic;

namespace StateMachine
{ 
    public class StateMachineTransitionBuilder
    {
        private List<Transition> _transitions = new List<Transition>();

        public void Register(States to, HashSet<States> from, Func<PlayerInputSnapshot, bool> condition, int priority)
        {
            _transitions.Add(new Transition(
                to,
                from,
                condition,
                priority
                ));
        }

        public List<Transition> Build()
        {
            return _transitions;
        }
    }
}
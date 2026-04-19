using Infrastructure.Input;
using System;
using System.Collections.Generic;

namespace StateMachine
{
    public readonly struct Transition
    {
        public readonly Type To;
        public readonly HashSet<Type> From;
        public readonly Func<InputSnapshot, bool> EnterCondition;
        public readonly int Priority;

        public Transition(Type to, HashSet<Type> from, Func<InputSnapshot, bool> enterCondition, int priority)
        {
            To = to;
            From = from;
            EnterCondition = enterCondition;
            Priority = priority;
        }

        public bool IsSatisfied(InputSnapshot inputSnapshot)
        {
            return EnterCondition(inputSnapshot);
        }
    }
}
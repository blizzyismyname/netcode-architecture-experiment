using Infrastructure.GameServices;
using System;
using System.Collections.Generic;

namespace StateMachine
{
    public readonly struct Transition
    {
        public readonly States To;
        public readonly HashSet<States> From;
        public readonly Func<PlayerInputSnapshot, bool> EnterCondition;
        public readonly int Priority;

        public Transition(States to, HashSet<States> from, Func<PlayerInputSnapshot, bool> enterCondition, int priority)
        {
            To = to;
            From = from;
            EnterCondition = enterCondition;
            Priority = priority;
        }

        public bool IsSatisfied(PlayerInputSnapshot inputSnapshot)
        {
            return EnterCondition(inputSnapshot);
        }
    }
}
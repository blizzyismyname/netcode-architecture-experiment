using Infrastructure.Input;
using StateMachine;
using System;
using System.Collections.Generic;

namespace Game.Entities
{
    public class PlayerFSMbuilder
    {
        public static FiniteStateMachine BuildFSM(PlayerLocomotion playerLocomotion, PlayerConfig playerConfig)
        {
            var states = new Dictionary<Type, IState>()
            {
                [typeof(PlayerIdleState)] = new PlayerIdleState(playerLocomotion),
                [typeof(PlayerMoveState)] = new PlayerMoveState(playerLocomotion, playerConfig)
            };

            var transitionsBuilder = new StateMachineTransitionBuilder();

            transitionsBuilder.Register(
                typeof(PlayerMoveState), 
                new HashSet<Type>() { typeof(PlayerMoveState), typeof(PlayerIdleState) },
                (InputSnapshot snapshot) => snapshot.InputVector.sqrMagnitude > float.Epsilon,
                0
                );

            transitionsBuilder.Register(
                typeof(PlayerIdleState), 
                new HashSet<Type>() { typeof(PlayerIdleState), typeof(PlayerMoveState) },
                (InputSnapshot _) => true,
                -1
                );

            var transitions = transitionsBuilder.Build();

            var fSM = new FiniteStateMachine(states, transitions);
            fSM.SetInitialState(typeof(PlayerIdleState));

            return fSM;
        }
    }
}
using Infrastructure.GameServices;
using StateMachine;
using System.Collections.Generic;

namespace Game.Entities
{
    public class PlayerFSMbuilder
    {
        public static FiniteStateMachine Build(
            PlayerLocomotion playerLocomotion, 
            PlayerConfig playerConfig,
            SurfaceChecker groundChecker,
            SurfaceChecker ceilingChecker,
            PlayerCoyoteTimeHandler coyoteTimeHandler,
            PlayerJumpBufferHandler jumpBufferHandler,
            PlayerColliderAdjuster playerColliderAdjuster)
        {
            var states = new Dictionary<States, IState>()
            {
                [States.Player_Idle] = new PlayerIdleState(playerLocomotion),
                [States.Player_Walk] = new PlayerWalkState(playerLocomotion, playerConfig),
                [States.Player_Sprint] = new PlayerSprintState(playerLocomotion, playerConfig),
                [States.Player_Crouch] = new PlayerCrouchState(playerLocomotion, playerColliderAdjuster, ceilingChecker, playerConfig),
                [States.Player_Airborne] = new PlayerAirborneState(playerLocomotion, playerConfig),
                [States.Player_Jump] = new PlayerJumpState(playerLocomotion)
            };

            var transitionsBuilder = new StateMachineTransitionBuilder();

            transitionsBuilder.Register(
                States.Player_Walk, 
                new HashSet<States>() { States.Player_Idle, States.Player_Walk, States.Player_Airborne, States.Player_Sprint, States.Player_Crouch, States.Player_Jump },
                (PlayerInputSnapshot snapshot) => snapshot.InputVector.sqrMagnitude > float.Epsilon,
                0
                );

            transitionsBuilder.Register(
                States.Player_Sprint, 
                new HashSet<States>() { States.Player_Idle, States.Player_Walk, States.Player_Airborne, States.Player_Sprint, States.Player_Crouch, States.Player_Jump },
                (PlayerInputSnapshot snapshot) => 
                snapshot.InputVector.sqrMagnitude > float.Epsilon 
                && snapshot.Sprint,
                1
                );

            transitionsBuilder.Register(
                States.Player_Jump, 
                new HashSet<States>() { States.Player_Idle, States.Player_Walk, States.Player_Sprint, States.Player_Crouch },
                (PlayerInputSnapshot snapshot) => coyoteTimeHandler.GetAndReset() && jumpBufferHandler.GetAndReset(),
                2
                );

            transitionsBuilder.Register(
                States.Player_Crouch, 
                new HashSet<States>() { States.Player_Idle, States.Player_Walk, States.Player_Airborne, States.Player_Sprint, States.Player_Crouch, States.Player_Jump },
                (PlayerInputSnapshot snapshot) => snapshot.Crouch,
                3
                );

            transitionsBuilder.Register(
                States.Player_Airborne, 
                new HashSet<States>() { States.Player_Idle, States.Player_Walk, States.Player_Airborne, States.Player_Sprint, States.Player_Crouch, States.Player_Jump },
                (PlayerInputSnapshot snapshot) => !groundChecker.Intersecting,
                4
                );

            transitionsBuilder.Register(
                States.Player_Idle, 
                new HashSet<States>() { States.Player_Idle, States.Player_Walk, States.Player_Airborne, States.Player_Sprint, States.Player_Crouch, States.Player_Jump },
                (PlayerInputSnapshot _) => true,
                -1
                );

            var transitions = transitionsBuilder.Build();

            var fSM = new FiniteStateMachine(states, transitions);
            fSM.SetInitialState(States.Player_Idle);

            return fSM;
        }
    }
}
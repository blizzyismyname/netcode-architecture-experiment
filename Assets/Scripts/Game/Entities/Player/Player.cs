using Infrastructure.Input;
using StateMachine;
using UnityEngine;
using Unity.Netcode;
using VContainer;
using System;

namespace Game.Entities
{
    public class Player : NetworkBehaviour
    {
        [Inject] private PlayerInput _playerInput;
        private PlayerLocomotion _locomotion;
        private FiniteStateMachine _stateMachine;

        public void Initialize(PlayerLocomotion playerLocomotion, PlayerConfig playerConfig)
        {
            _locomotion = playerLocomotion;
            _stateMachine = new PlayerFSMbuilder().BuildFSM(_locomotion, _playerInput, playerConfig);
        }

        private void Update()
        {
            if (!IsOwner)
                return;

            _stateMachine.Tick();
            _locomotion.ApplyInertia();
        }
    }
}

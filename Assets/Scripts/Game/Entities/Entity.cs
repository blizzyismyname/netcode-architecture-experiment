using Unity.Netcode;
using StateMachine;
using UnityEngine;

namespace Game.Entities
{
    public abstract class Entity : NetworkBehaviour
    {
        protected FiniteStateMachine _stateMachine;
    }
}

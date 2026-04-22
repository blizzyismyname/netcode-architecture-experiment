using StateMachine;
using Unity.Netcode;
using UnityEngine;

namespace Game.Entities
{
    public struct PlayerState : INetworkSerializable
    {
        public uint Tick;

        public Vector3 Position;
        public Vector3 LocalVelocity;
        public Quaternion HeadLocalRotation;
        public Quaternion PlayerRotation;
        public States StateMachineState;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Tick);
            serializer.SerializeValue(ref Position);
            serializer.SerializeValue(ref LocalVelocity);
            serializer.SerializeValue(ref HeadLocalRotation);
            serializer.SerializeValue(ref PlayerRotation);
            serializer.SerializeValue(ref StateMachineState);
        }
    }
}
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
        public float Yaw;
        public float Pitch;
        public States StateMachineState;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Tick);
            serializer.SerializeValue(ref Position);
            serializer.SerializeValue(ref LocalVelocity);
            serializer.SerializeValue(ref Yaw);
            serializer.SerializeValue(ref Pitch);
            serializer.SerializeValue(ref StateMachineState);
        }

        public override string ToString()
        {
            return $"PlayerState [Tick: {Tick} | Pos: {Position} | Vel: {LocalVelocity} | Yaw: {Yaw:F1} | Pitch: {Pitch:F1} | State: {StateMachineState}]";
        }
    }
}
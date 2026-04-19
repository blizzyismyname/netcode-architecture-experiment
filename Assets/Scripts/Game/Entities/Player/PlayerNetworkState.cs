using Unity.Netcode;
using UnityEngine;

namespace Game.Entities
{
    public struct PlayerNetworkState : INetworkSerializable
    {
        public uint Tick;

        public Vector3 Position;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Tick);
            serializer.SerializeValue(ref Position);
        }
    }
}
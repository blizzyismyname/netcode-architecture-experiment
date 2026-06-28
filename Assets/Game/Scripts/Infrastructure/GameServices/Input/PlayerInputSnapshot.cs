using Infrastructure.Utils;
using Unity.Netcode;
using UnityEngine;

namespace Infrastructure.GameServices
{
    public struct PlayerInputSnapshot : INetworkSerializable
    {
        public uint Tick;
        public float MoveX;
        public float MoveY;
        public bool Jump;
        public bool Crouch;
        public bool Sprint;

        public float LookDeltaX;
        public float LookDeltaY;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Tick);

            if (serializer.IsWriter)
            {
                short moveXShort = MoveX.CompressOne();
                short moveYShort = MoveY.CompressOne();

                serializer.SerializeValue(ref moveXShort);
                serializer.SerializeValue(ref moveYShort);
            }
            else
            {
                short moveXShort = 0;
                short moveYShort = 0;

                serializer.SerializeValue(ref moveXShort);
                serializer.SerializeValue(ref moveYShort);

                MoveX = moveXShort.DecompressFloatOne();
                MoveY = moveYShort.DecompressFloatOne();
            }

            byte buttons = 0;
            if (serializer.IsWriter)
            {
                if (Jump) buttons |= 1;
                if (Crouch) buttons |= (1 << 1);
                if (Sprint) buttons |= (1 << 2);
                serializer.SerializeValue(ref buttons);
            }
            else
            {
                serializer.SerializeValue(ref buttons);
                Jump = (buttons & 1) != 0;
                Crouch = (buttons & (1 << 1)) != 0;
                Sprint = (buttons & (1 << 2)) != 0;
            }

            serializer.SerializeValue(ref LookDeltaX);
            serializer.SerializeValue(ref LookDeltaY);
        }

        public Vector2 InputVector => new Vector2(MoveX, MoveY);
        public Vector2 LookVectorDelta => new Vector2(LookDeltaX, LookDeltaY);

        public void SetTick(uint tick)
        {
            Tick = tick;
        }

        public override string ToString()
        {
            return $"Tick: {Tick}, MoveX: {MoveX}, MoveY: {MoveY}";
        }
    }
}
using System.Collections.Generic;

namespace Infrastructure.Networking
{
    internal class ConnectionDataBuffer
    {
        private Dictionary<ulong, byte[]> _pendingConnections = new Dictionary<ulong, byte[]>();

        public void AddConnectionData(ulong connectionId, byte[] connectionData)
        {
            _pendingConnections.Add(connectionId, connectionData);
        }

        public void RemoveConnectionData(ulong connectionId)
        {
            _pendingConnections.Remove(connectionId);
        }

        public bool TryGetConnectionData(ulong connectionId, out byte[] connectionData)
        {
            return _pendingConnections.TryGetValue(connectionId, out connectionData);
        }
        
        public bool ContainsId(ulong connectionId)
        {
            return _pendingConnections.ContainsKey(connectionId);
        }
    }
}
using System;
using System.Threading;

namespace CNL
{
    internal sealed class LogBuffer
    {
        private LogEntry[] _mainThread;
        private LogEntry[] _traceThread;

        private int _mainThreadBufferSize;
        private int _traceThreadBufferSize;

        private int _mainThreadHead;
        private int _traceThreadHead;

        private int _mainThreadCount;
        private int _traceThreadCount;

        private int _version;

        public int Version => _version;

        public LogBuffer(BufferConfig bufferConfig)
        {
            FetchBufferSize(bufferConfig);
        }

        public void AddMainThread(LogEntry entry)
        {
            _mainThreadHead %= _mainThreadBufferSize;
            _mainThread[_mainThreadHead] = entry;
            _mainThreadHead++;
            _mainThreadCount = Math.Min(_mainThreadCount + 1, _mainThreadBufferSize);

            _version++;
        }

        public void AddTraceThread(LogEntry entry)
        {
            _traceThreadHead %= _traceThreadBufferSize;
            _traceThread[_traceThreadHead] = entry;
            _traceThreadHead++;
            _traceThreadCount = Math.Min(_traceThreadCount + 1, _traceThreadBufferSize);

            _version++;
        }

        public void Clear()
        {
            if (_mainThread != null) Array.Clear(_mainThread, 0, _mainThread.Length);
            _mainThreadHead = 0;
            _mainThreadCount = 0;

            if (_traceThread != null) Array.Clear(_traceThread, 0, _traceThread.Length);
            _traceThreadHead = 0;
            _traceThreadCount = 0;

            _version++;
        }

        public void FetchBufferSize(BufferConfig bufferConfig)
        {
            if (bufferConfig.TraceThreadBufferSize <= 0 || bufferConfig.MainThreadBufferSize <= 0)
                return;

            bool changed = false;

            if (_mainThread == null)
            {
                _mainThread = new LogEntry[bufferConfig.MainThreadBufferSize];
                _mainThreadBufferSize = bufferConfig.MainThreadBufferSize;
                changed = true;
            }
            else if (bufferConfig.MainThreadBufferSize != _mainThreadBufferSize)
            {
                ResizeBuffer(ref _mainThread, ref _mainThreadHead, ref _mainThreadCount,
                    _mainThreadBufferSize, bufferConfig.MainThreadBufferSize);
                _mainThreadBufferSize = bufferConfig.MainThreadBufferSize;
                changed = true;
            }

            if (_traceThread == null)
            {
                _traceThread = new LogEntry[bufferConfig.TraceThreadBufferSize];
                _traceThreadBufferSize = bufferConfig.TraceThreadBufferSize;
                changed = true;
            }
            else if (bufferConfig.TraceThreadBufferSize != _traceThreadBufferSize)
            {
                ResizeBuffer(ref _traceThread, ref _traceThreadHead, ref _traceThreadCount,
                    _traceThreadBufferSize, bufferConfig.TraceThreadBufferSize);
                _traceThreadBufferSize = bufferConfig.TraceThreadBufferSize;
                changed = true;
            }

            if (changed)
                _version++;
        }

        public LogEntry[] GetAllEntries()
        {
            var mainOrdered = new LogEntry[_mainThreadCount];
            CopyOrdered(_mainThread, _mainThreadHead, _mainThreadCount, _mainThreadBufferSize, mainOrdered);

            LogEntry[] traceOrdered;
            traceOrdered = new LogEntry[_traceThreadCount];
            CopyOrdered(_traceThread, _traceThreadHead, _traceThreadCount, _traceThreadBufferSize, traceOrdered);

            int totalCount = mainOrdered.Length + traceOrdered.Length;
            if (totalCount == 0) return Array.Empty<LogEntry>();

            var result = new LogEntry[totalCount];
            int i = 0, j = 0, k = 0;

            while (i < mainOrdered.Length && j < traceOrdered.Length)
            {
                if (mainOrdered[i].TimeStamp <= traceOrdered[j].TimeStamp)
                    result[k++] = mainOrdered[i++];
                else
                    result[k++] = traceOrdered[j++];
            }

            while (i < mainOrdered.Length) result[k++] = mainOrdered[i++];
            while (j < traceOrdered.Length) result[k++] = traceOrdered[j++];

            return result;
        }

        private static void CopyOrdered(LogEntry[] buffer, int head, int count, int size, LogEntry[] dest)
        {
            if (count == 0 || buffer == null) return;

            if (count < size)
            {
                Array.Copy(buffer, 0, dest, 0, count);
            }
            else
            {
                int firstLen = size - head;
                Array.Copy(buffer, head, dest, 0, firstLen);
                Array.Copy(buffer, 0, dest, firstLen, head);
            }
        }

        private static void ResizeBuffer(ref LogEntry[] buffer, ref int head, ref int count, int oldSize, int newSize)
        {
            var ordered = new LogEntry[count];
            CopyOrdered(buffer, head, count, oldSize, ordered);

            var newBuffer = new LogEntry[newSize];

            if (count <= newSize)
            {
                Array.Copy(ordered, 0, newBuffer, 0, count);
                head = count % newSize;
            }
            else
            {
                int skip = count - newSize;
                Array.Copy(ordered, skip, newBuffer, 0, newSize);
                head = 0;
                count = newSize;
            }

            buffer = newBuffer;
        }
    }
}
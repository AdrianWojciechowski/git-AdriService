using System;
using System.Collections.Generic;
using System.Text;

namespace projServiceAdri
{
    public sealed class LogBuffer
    {
        private readonly object _lock = new();
        private readonly List<string> _lines = new();
        private const int MaxLines = 500;

        public void Add(string message)
        {
            lock (_lock)
            {
                _lines.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
                if (_lines.Count > MaxLines)
                    _lines.RemoveRange(0, _lines.Count - MaxLines);
            }
        }

        public string[] ReadAll()
        {
            lock (_lock)
            {
                return _lines.ToArray();
            }
        }
    }
}
